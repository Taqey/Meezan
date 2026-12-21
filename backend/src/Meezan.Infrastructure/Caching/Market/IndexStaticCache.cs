using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Caching;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// Static index data (index header + constituents, no prices) backed by FusionCache (L1 + Redis L2).
/// </summary>
public sealed class IndexStaticCache : IIndexStaticCache
{
    private const string SchemaVersion = "v2";
    private static readonly TimeSpan L1Ttl = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan L2Ttl = TimeSpan.FromDays(7);
    private static readonly TimeSpan FailureCooldown = TimeSpan.FromSeconds(30);

    private readonly IServiceScopeFactory _scopes;
    private readonly IMarketCacheService _cache;
    private readonly ILogger<IndexStaticCache> _logger;
    private readonly ConcurrentDictionary<string, DateTime> _failedUntil = new();

    public IndexStaticCache(
        IServiceScopeFactory scopes,
        IMarketCacheService cache,
        ILogger<IndexStaticCache> logger)
    {
        _scopes = scopes;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IndexStaticEntry?> GetAsync(string indexCode, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var key = (indexCode ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(key)) return null;

        if (_failedUntil.TryGetValue(key, out var until) && until > DateTime.UtcNow)
            return await BuildAsync(key, ct);

        var cacheKey = CacheKey(key);
        var cached = await _cache.GetAsync<IndexStaticEntry>(cacheKey, ct);
        if (IsComplete(cached)) return cached;

        try
        {
            var entry = await _cache.GetOrSetAsync<IndexStaticEntry?>(
                cacheKey,
                async token => await BuildAsync(key, token),
                L1Ttl,
                L2Ttl,
                ct);

            if (!IsComplete(entry))
            {
                await _cache.RemoveAsync(cacheKey, ct);
            }

            return entry;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _failedUntil[key] = DateTime.UtcNow + FailureCooldown;
            _logger.LogWarning(ex, "Index static build failed for {Index}; direct SQL for {Seconds}s.", key, FailureCooldown.TotalSeconds);
            throw;
        }
    }

    public async Task InvalidateAsync(string? indexCode = null, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(indexCode))
        {
            var key = indexCode.Trim().ToUpperInvariant();
            await _cache.RemoveAsync(CacheKey(key), ct);
            return;
        }

        var defaultKeys = new[] { "SECTORAL-INDICES", "EGX30", "EGX70", "EGX100", "EGX33", "TAMAYUZ" };
        foreach (var k in defaultKeys)
        {
            await _cache.RemoveAsync(CacheKey(k), ct);
        }
    }

    private static string CacheKey(string upperCode) => $"{SchemaVersion}:index_static:{upperCode}";

    private static bool IsComplete(IndexStaticEntry? e) => e is { Complete: true } && e.Rows.Count > 0;

    /// <summary>Set-based build: exactly 3 SQL commands, whatever the constituent count.</summary>
    private async Task<IndexStaticEntry?> BuildAsync(string upperCode, CancellationToken ct)
    {
        using var scope = _scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var idx = await db.Indices.AsNoTracking()
            .Where(i => i.Code.ToUpper() == upperCode)
            .Select(i => new { i.Id, i.Code, i.NameAr, i.NameEn, i.LastUpdated })
            .FirstOrDefaultAsync(ct);
        if (idx == null) return null;

        var rows = upperCode == "SECTORAL-INDICES"
            ? await db.Stocks.AsNoTracking()
                .Where(s => s.SectorId != null && s.DataStatus == StockDataStatus.Active && s.IsActive)
                .Select(s => new IndexStaticRow
                {
                    StockId = s.Id,
                    Ticker = s.Ticker,
                    NameAr = s.NameAr,
                    NameEn = s.NameEn,
                    SectorNameAr = s.Sector != null ? s.Sector.NameAr : null,
                    Weight = null
                })
                .ToListAsync(ct)
            : await db.IndexConstituents.AsNoTracking()
                .Where(ic => ic.IndexId == idx.Id && ic.Stock != null && ic.Stock.DataStatus == StockDataStatus.Active && ic.Stock.IsActive)
                .Select(ic => new IndexStaticRow
                {
                    StockId = ic.StockId,
                    Ticker = ic.Stock!.Ticker,
                    NameAr = ic.Stock.NameAr,
                    NameEn = ic.Stock.NameEn,
                    SectorNameAr = ic.Stock.Sector != null ? ic.Stock.Sector.NameAr : null,
                    Weight = ic.Weight
                })
                .ToListAsync(ct);

        var stockIds = rows.Select(r => r.StockId).ToList();
        var codePairs = await db.IndexConstituents.AsNoTracking()
            .Where(c => c.Index != null && stockIds.Contains(c.StockId))
            .Select(c => new { c.StockId, Code = c.Index!.Code })
            .ToListAsync(ct);

        ct.ThrowIfCancellationRequested();
        var codesByStock = codePairs.ToLookup(p => p.StockId, p => p.Code);
        foreach (var r in rows)
        {
            var codes = codesByStock[r.StockId].Distinct().ToList();
            if (upperCode == "SECTORAL-INDICES" && !codes.Contains("Sectoral-Indices"))
            {
                codes.Add("Sectoral-Indices");
            }
            r.IndexCodes = codes;
        }

        return new IndexStaticEntry
        {
            IndexId = idx.Id,
            Code = idx.Code,
            NameAr = idx.NameAr,
            NameEn = idx.NameEn,
            LastUpdated = idx.LastUpdated,
            Rows = rows,
            Complete = true
        };
    }
}
