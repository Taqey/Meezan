namespace Meezan.Application.Common.Interfaces.NoSql;

public sealed record NoSqlHealthStatus(
    bool Enabled,
    bool Connected,
    string DatabaseName,
    long FundNavPointsCount,
    long StockSnapshotsCount,
    long FundGraphNodesCount,
    long SyncAuditLogsCount,
    string? Error = null);
