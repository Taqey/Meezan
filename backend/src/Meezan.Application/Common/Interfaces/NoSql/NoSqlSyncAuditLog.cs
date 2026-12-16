namespace Meezan.Application.Common.Interfaces.NoSql;

public sealed record NoSqlSyncAuditLog(
    string Source,
    string Action,
    int ItemsAffected,
    bool Success,
    string? Message,
    DateTime CreatedAtUtc);
