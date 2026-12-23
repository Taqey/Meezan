namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <summary>Who changed what in the admin. Before and After are JSON. Never use it for users' own money.</summary>
public sealed record AuditRecorded(string Entity, string EntityId, string ChangedBy, string? Before, string? After, DateTime ChangedAt) : OutboxEvent;
