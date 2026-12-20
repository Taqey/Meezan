using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.NoSql;
using Meezan.Application.Common.Interfaces.ReadServices.Market;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Infrastructure.Persistence.ReadServices.Market;

public sealed class NoSqlMarketReadService : INoSqlMarketReadService
{
    private readonly IMarketCacheService _cache;
    private readonly IMarketNoSqlStore _mongo;

    public NoSqlMarketReadService(IMarketCacheService cache, IMarketNoSqlStore mongo)
    {
        _cache = cache;
        _mongo = mongo;
    }

    public async Task<NoSqlHealthDto> GetHealthAsync(CancellationToken cancellationToken)
    {
        var redisPing = await _cache.PingAsync(cancellationToken);
        var mongoHealth = await _mongo.GetHealthAsync(cancellationToken);
        return new NoSqlHealthDto(
            L1OutputCache: "Active",
            L2Cache: new NoSqlL2CacheStatusDto(_cache.ProviderName, redisPing),
            L3MongoDb: mongoHealth,
            L4SqlServer: "Active (ACID)");
    }

    public async Task<NoSqlFundHistoryDto> GetFundHistoryAsync(
        string slug,
        string range,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"nosql:fund-hist:{slug.ToLowerInvariant()}:{range.ToUpperInvariant()}";
        var cached = await _cache.GetAsync<List<NoSqlNavPoint>>(cacheKey, cancellationToken);
        if (cached is not null && cached.Count > 0)
            return new NoSqlFundHistoryDto("L2-Redis", slug, range, cached.Count, cached);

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

        var points = await _mongo.GetFundNavHistoryAsync(slug, fromUtc, cancellationToken);
        if (points.Count > 0)
            await _cache.SetAsync(cacheKey, points, TimeSpan.FromMinutes(5), cancellationToken);

        return new NoSqlFundHistoryDto("L3-MongoDB", slug, range, points.Count, points);
    }

    public async Task<NoSqlSimilarFundsGraphDto> GetSimilarFundsGraphAsync(
        string slug,
        int depth,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"nosql:fund-graph:{slug.ToLowerInvariant()}:d{depth}";
        var cached = await _cache.GetAsync<List<NoSqlFundGraphNode>>(cacheKey, cancellationToken);
        if (cached is not null && cached.Count > 0)
            return new NoSqlSimilarFundsGraphDto("L2-Redis", slug, depth, cached.Count, cached);

        var nodes = await _mongo.GetSimilarFundsGraphAsync(slug, depth, cancellationToken);
        if (nodes.Count > 0)
            await _cache.SetAsync(cacheKey, nodes, TimeSpan.FromMinutes(10), cancellationToken);

        return new NoSqlSimilarFundsGraphDto("L3-MongoDB-$graphLookup", slug, depth, nodes.Count, nodes);
    }

    public async Task<NoSqlStockSnapshotResultDto?> GetStockSnapshotAsync(
        string ticker,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"nosql:stock:{ticker.ToUpperInvariant()}";
        var cached = await _cache.GetAsync<NoSqlStockSnapshot>(cacheKey, cancellationToken);
        if (cached is not null)
            return new NoSqlStockSnapshotResultDto("L2-Redis", cached);

        var snap = await _mongo.GetStockSnapshotAsync(ticker, cancellationToken);
        if (snap is null)
            return null;

        await _cache.SetAsync(cacheKey, snap, TimeSpan.FromMinutes(5), cancellationToken);
        return new NoSqlStockSnapshotResultDto("L3-MongoDB", snap);
    }
}
