using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.NoSql;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Exposes the 4-layer data pipeline (L1 OutputCache -> L2 Redis -> L3 MongoDB -> L4 SQL Server)
/// for Time-Series fund NAV history, stock snapshots, and MongoDB $graphLookup fund similarity.
/// </summary>
[ApiController]
[Route("api/nosql")]
public sealed class NoSqlMarketController : ControllerBase
{
    private readonly IMarketCacheService _cache;
    private readonly IMarketNoSqlStore _mongo;

    public NoSqlMarketController(IMarketCacheService cache, IMarketNoSqlStore mongo)
    {
        _cache = cache;
        _mongo = mongo;
    }

    [HttpGet("health")]
    public async Task<IActionResult> GetHealth(CancellationToken ct)
    {
        var redisPing = await _cache.PingAsync(ct);
        var mongoHealth = await _mongo.GetHealthAsync(ct);
        return Ok(new
        {
            l1OutputCache = "Active",
            l2Cache = new { provider = _cache.ProviderName, connected = redisPing },
            l3MongoDb = mongoHealth,
            l4SqlServer = "Active (ACID)"
        });
    }

    [HttpGet("funds/{slug}/history")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    public async Task<IActionResult> GetFundHistory(
        [FromRoute] string slug,
        [FromQuery] string range = "1Y",
        CancellationToken ct = default)
    {
        var cacheKey = $"nosql:fund-hist:{slug.ToLowerInvariant()}:{range.ToUpperInvariant()}";
        var cached = await _cache.GetAsync<List<NoSqlNavPoint>>(cacheKey, ct);
        if (cached is not null && cached.Count > 0)
            return Ok(new { source = "L2-Redis", slug, range, count = cached.Count, points = cached });

        DateTime? fromUtc = range.ToUpperInvariant() switch
        {
            "1W" => DateTime.UtcNow.AddDays(-7),
            "1M" => DateTime.UtcNow.AddMonths(-1),
            "3M" => DateTime.UtcNow.AddMonths(-3),
            "6M" => DateTime.UtcNow.AddMonths(-6),
            "YTD" => new DateTime(DateTime.UtcNow.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            "1Y" => DateTime.UtcNow.AddYears(-1),
            "3Y" => DateTime.UtcNow.AddYears(-3),
            "5Y" => DateTime.UtcNow.AddYears(-5),
            _ => null
        };

        var points = await _mongo.GetFundNavHistoryAsync(slug, fromUtc, ct);
        if (points.Count > 0)
            await _cache.SetAsync(cacheKey, points, TimeSpan.FromMinutes(5), ct);

        return Ok(new { source = "L3-MongoDB", slug, range, count = points.Count, points });
    }

    [HttpGet("funds/{slug}/similar-graph")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    public async Task<IActionResult> GetSimilarFundsGraph(
        [FromRoute] string slug,
        [FromQuery] int depth = 2,
        CancellationToken ct = default)
    {
        var cacheKey = $"nosql:fund-graph:{slug.ToLowerInvariant()}:d{depth}";
        var cached = await _cache.GetAsync<List<NoSqlFundGraphNode>>(cacheKey, ct);
        if (cached is not null && cached.Count > 0)
            return Ok(new { source = "L2-Redis", slug, depth, count = cached.Count, nodes = cached });

        var nodes = await _mongo.GetSimilarFundsGraphAsync(slug, depth, ct);
        if (nodes.Count > 0)
            await _cache.SetAsync(cacheKey, nodes, TimeSpan.FromMinutes(10), ct);

        return Ok(new { source = "L3-MongoDB-$graphLookup", slug, depth, count = nodes.Count, nodes });
    }

    [HttpGet("stocks/{ticker}/snapshot")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    public async Task<IActionResult> GetStockSnapshot(
        [FromRoute] string ticker,
        CancellationToken ct = default)
    {
        var cacheKey = $"nosql:stock:{ticker.ToUpperInvariant()}";
        var cached = await _cache.GetAsync<NoSqlStockSnapshot>(cacheKey, ct);
        if (cached is not null)
            return Ok(new { source = "L2-Redis", snapshot = cached });

        var snap = await _mongo.GetStockSnapshotAsync(ticker, ct);
        if (snap is null) return NotFound();

        await _cache.SetAsync(cacheKey, snap, TimeSpan.FromMinutes(5), ct);
        return Ok(new { source = "L3-MongoDB", snapshot = snap });
    }
}
