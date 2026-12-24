namespace Meezan.Domain.Entities.Platform;

/// <summary>Work to do after the transaction that wrote it: evict caches, update MongoDB.</summary>
public sealed class OutboxMessage
{
    private OutboxMessage() { }

    public long Id { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTime OccurredAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }
    public int Attempts { get; private set; }

    /// <summary>Not picked up before this moment: a lease while a worker holds it, a delay after a failure.</summary>
    public DateTime AvailableAt { get; private set; }
    public string? LastError { get; private set; }

    public static OutboxMessage Create(string type, string payload, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        return new OutboxMessage { Type = type, Payload = payload, OccurredAt = now, AvailableAt = now };
    }
}
