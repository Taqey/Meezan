namespace Meezan.Infrastructure.Outbox;

internal sealed record OutboxRow(long Id, string Type, string Payload, int Attempts);
