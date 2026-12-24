namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

public sealed class AuditLogDocument
{
    /// <summary>Made from what caused it (outbox:12, split:ORHD:2026-09-28), so writing it twice keeps one.</summary>
    public required string Id { get; init; }
    public required string Entity { get; init; }
    public required string EntityId { get; init; }
    public required string ChangedBy { get; init; }
    public string? Before { get; init; }
    public string? After { get; init; }
    public DateTime ChangedAt { get; init; }
}
