using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Caching;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// Builds and caches fund price snapshots and per-fund price history points.
/// </summary>
public sealed class FundPricesCache : IFundPricesCache
{
    private static readonly TimeSpan L1Ttl = TimeSpan.FromMinutes(10);

    private readonly IServiceScopeFactory _scopes;
    private readonly IFundCacheStateStore _state;
    private readonly SemaphoreSlim _snapshotLock = new(1, 1);

    public FundPricesCache(IServiceScopeFactory scopes, IFundCacheStateStore state)
    {
        _scopes = scopes;
        _state = state;
    }

    public async Task<Dictionary<int, CachedFundPriceSnapshot>> GetSnapshotAsync(CancellationToken ct = default)
    {
        var ver = await _state.GetDatasetVersionAsync("prices", ct);
        var key = _state.BuildVersionedKey("prices_snapshot", ver);

        var cached = await _state.GetAsync<Dictionary<int, CachedFundPriceSnapshot>>(key, ct);
        if (cached != null)
        {
            _state.RecordL1Hit();
            return cached;
        }

        _state.RecordL1Miss();
        _state.RecordL2Miss();

        await _snapshotLock.WaitAsync(ct);
        try
        {
            var recheck = await _state.GetAsync<Dictionary<int, CachedFundPriceSnapshot>>(key, ct);
            if (recheck != null) return recheck;

            var rebuilt = await RebuildSnapshotAsync(ct);
            await _state.SetAsync(key, rebuilt, L1Ttl, ct);
            return rebuilt;
        }
        finally
        {
            _snapshotLock.Release();
        }
    }

    public async Task<List<CachedPricePoint>> GetHistoryAsync(int fundId, CancellationToken ct = default)
    {
        var ver = await _state.GetDatasetVersionAsync("prices", ct);
        var key = _state.BuildVersionedKey($"price_history:{fundId}", ver);

        var cached = await _state.GetAsync<List<CachedPricePoint>>(key, ct);
        if (cached != null)
        {
            _state.RecordL1Hit();
            return cached;
        }

        using var scope = _scopes.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
        var points = await repo.GetByFundIdAsync(fundId, ct);
        var dtos = points.Select(p => new CachedPricePoint
        {
            Date = p.Date,
            Price = p.Price,
            Change = p.Change,
            Performance = p.Performance
        }).ToList();

        await _state.SetAsync(key, dtos, L1Ttl, ct);
        return dtos;
    }

    private async Task<Dictionary<int, CachedFundPriceSnapshot>> RebuildSnapshotAsync(CancellationToken ct)
    {
        using var scope = _scopes.CreateScope();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var funds = await fundRepo.GetAllAsync(ct);

        return funds.ToDictionary(f => f.Id, f => new CachedFundPriceSnapshot
        {
            FundId = f.Id,
            CurrentPrice = f.CurrentPrice,
            DailyChange = f.DailyChange,
            Return1M = f.Return1M,
            Return3M = f.Return3M,
            Return6M = f.Return6M,
            Return1Y = f.Return1Y,
            Return3Y = f.Return3Y,
            PricesUpdatedAt = f.PricesUpdatedAt
        });
    }
}
