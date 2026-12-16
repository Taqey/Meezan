using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Caching;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// Facade coordinating fund classification, static catalog, prices, and cache invalidation.
/// </summary>
public sealed class FundCacheService : IFundCacheService
{
    private readonly IFundCacheStateStore _state;
    private readonly IFundClassificationCache _classification;
    private readonly IFundStaticCatalogCache _staticCatalog;
    private readonly IFundPricesCache _prices;
    private readonly ILogger<FundCacheService> _logger;

    public FundCacheService(
        IFundCacheStateStore state,
        IFundClassificationCache classification,
        IFundStaticCatalogCache staticCatalog,
        IFundPricesCache prices,
        ILogger<FundCacheService> logger)
    {
        _state = state;
        _classification = classification;
        _staticCatalog = staticCatalog;
        _prices = prices;
        _logger = logger;
    }

    public Task<CachedClassificationDataset> GetClassificationDatasetAsync(CancellationToken ct = default) =>
        _classification.GetAsync(ct);

    public Task<Dictionary<int, CachedFundStatic>> GetStaticFundsAsync(CancellationToken ct = default) =>
        _staticCatalog.GetAsync(ct);

    public Task<Dictionary<int, CachedFundPriceSnapshot>> GetPricesSnapshotAsync(CancellationToken ct = default) =>
        _prices.GetSnapshotAsync(ct);

    public Task<List<CachedPricePoint>> GetPriceHistoryAsync(int fundId, CancellationToken ct = default) =>
        _prices.GetHistoryAsync(fundId, ct);

    public async Task InvalidateCatalogAsync(CancellationToken ct = default)
    {
        await _state.BumpVersionAsync("catalog", ct);
        _ = Task.Run(async () =>
        {
            try
            {
                await _classification.GetAsync(CancellationToken.None);
                await _staticCatalog.GetAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Background warm up after catalog invalidation failed");
            }
        });
    }

    public async Task InvalidatePricesAsync(CancellationToken ct = default)
    {
        await _state.BumpVersionAsync("prices", ct);
        _ = Task.Run(async () =>
        {
            try
            {
                await _prices.GetSnapshotAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Background warm up after prices invalidation failed");
            }
        });
    }

    public async Task ClearFundCacheAsync(CancellationToken ct = default)
    {
        await _state.ClearAllAsync(ct);
        await InvalidateCatalogAsync(ct);
        await InvalidatePricesAsync(ct);
    }

    public async Task RebuildAllAsync(CancellationToken ct = default)
    {
        await InvalidateCatalogAsync(ct);
        await InvalidatePricesAsync(ct);
        await _classification.GetAsync(ct);
        await _staticCatalog.GetAsync(ct);
        await _prices.GetSnapshotAsync(ct);
    }

    public Task<CacheStatusDto> GetStatusAsync(CancellationToken ct = default) =>
        _state.GetStatusAsync(ct);
}
