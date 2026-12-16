namespace Meezan.Application.Common.Interfaces.NoSql;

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
