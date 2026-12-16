using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Caching;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// Static sector data (Id, NameAr, NameEn) backed by FusionCache (L1 + Redis L2).
/// </summary>
public sealed class SectorStaticCache : ISectorStaticCache
{
    private const string CacheKey = "v1:sectors_static";
    private static readonly TimeSpan L1Ttl = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan L2Ttl = TimeSpan.FromDays(7);
    private static readonly TimeSpan FailureCooldown = TimeSpan.FromSeconds(30);

    private readonly IServiceScopeFactory _scopes;
    private readonly IMarketCacheService _cache;
    private readonly ILogger<SectorStaticCache> _logger;
    private DateTime _failedUntilUtc = DateTime.MinValue;

    public SectorStaticCache(
        IServiceScopeFactory scopes,
        IMarketCacheService cache,
        ILogger<SectorStaticCache> logger)
    {
        _scopes = scopes;
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<SectorStaticEntry>> GetAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (_failedUntilUtc > DateTime.UtcNow)
            return await BuildAsync(ct);

        var cached = await _cache.GetAsync<List<SectorStaticEntry>>(CacheKey, ct);
        if (cached is { Count: > 0 }) return cached;

        try
        {
            var result = await _cache.GetOrSetAsync(
                CacheKey,
                async token => await BuildAsync(token),
                L1Ttl,
                L2Ttl,
                ct);

            if (result is not { Count: > 0 })
            {
                await _cache.RemoveAsync(CacheKey, ct);
            }

            return result;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _failedUntilUtc = DateTime.UtcNow + FailureCooldown;
            _logger.LogWarning(ex, "Sector static build failed; direct SQL for {Seconds}s.", FailureCooldown.TotalSeconds);
            throw;
        }
    }

    private async Task<List<SectorStaticEntry>> BuildAsync(CancellationToken ct)
    {
        using var scope = _scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await db.Sectors.AsNoTracking()
            .Select(s => new SectorStaticEntry
            {
                Id = s.Id,
                NameAr = s.NameAr,
                NameEn = s.NameEn
            })
            .ToListAsync(ct);
    }
}
