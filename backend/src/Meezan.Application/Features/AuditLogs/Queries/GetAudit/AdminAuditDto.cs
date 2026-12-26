namespace Meezan.Application.Features.AuditLogs.Queries.GetAudit;

/// <param name="Before">JSON, as it was.</param>
/// <param name="After">JSON, as it became.</param>
public sealed record AdminAuditDto(
    string EntityId,
    string ChangedBy,
    DateTime ChangedAt,
    string? Before,
    string? After,
    string? Entity = null,
    string? Action = null);
