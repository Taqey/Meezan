namespace Meezan.Infrastructure.NoSqlV1.Documents;

public sealed class AuditLogDocument
{
    /// <summary>The outbox message id, so sending it twice writes it once.</summary>
    public long Id { get; init; }
    public required string Entity { get; init; }
    public required string EntityId { get; init; }
    public required string ChangedBy { get; init; }
    public string? Before { get; init; }
    public string? After { get; init; }
    public DateTime ChangedAt { get; init; }
}
