namespace Meezan.Application.Common.Interfaces.NoSql;

public sealed record NoSqlNavPoint(DateTime Date, decimal Nav);

public sealed record NoSqlStockSnapshot(
    string Ticker,
    decimal? Price,
    decimal? PeRatio,
    decimal? PegRatio,
    decimal? EarningsGrowthPct,
    decimal? RevenueGrowthPct,
    DateTime UpdatedAtUtc);

public sealed record NoSqlFundGraphNode(
    string Slug,
    string NameAr,
    string? ManagerAr,
    decimal? LatestNav,
    decimal? Return1Y,
    List<string> SimilarSlugs,
    int Depth = 0);

public sealed record NoSqlSyncAuditLog(
    string Source,
    string Action,
    int ItemsAffected,
    bool Success,
    string? Message,
    DateTime CreatedAtUtc);

public sealed record NoSqlHealthStatus(
    bool Enabled,
    bool Connected,
    string DatabaseName,
    long FundNavPointsCount,
    long StockSnapshotsCount,
    long FundGraphNodesCount,
    long SyncAuditLogsCount,
    string? Error = null);

/// <summary>
/// Primary NoSQL (MongoDB Atlas) store for Time-Series NAV history,
/// stock valuation snapshots, fund similarity graphs ($graphLookup),
/// and TTL-managed sync audit logs.
/// </summary>
public interface IMarketNoSqlStore
{
    Task<NoSqlHealthStatus> GetHealthAsync(CancellationToken ct = default);
    Task<List<NoSqlNavPoint>> GetFundNavHistoryAsync(string slug, DateTime? fromUtc = null, CancellationToken ct = default);
    Task UpsertFundNavHistoryAsync(string slug, IEnumerable<NoSqlNavPoint> points, CancellationToken ct = default);
    Task<List<NoSqlFundGraphNode>> GetSimilarFundsGraphAsync(string slug, int maxDepth = 2, CancellationToken ct = default);
    Task<NoSqlStockSnapshot?> GetStockSnapshotAsync(string ticker, CancellationToken ct = default);
    Task UpsertStockSnapshotsAsync(IEnumerable<NoSqlStockSnapshot> snapshots, CancellationToken ct = default);
    Task WriteSyncAuditLogAsync(NoSqlSyncAuditLog log, CancellationToken ct = default);
}
