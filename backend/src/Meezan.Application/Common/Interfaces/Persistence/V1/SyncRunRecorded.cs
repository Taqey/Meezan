namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <summary>What one refresh of the market data did.</summary>
public sealed record SyncRunRecorded(string Source, DateTime StartedAt, DateTime FinishedAt, bool Succeeded, int Updated, int Skipped, IReadOnlyList<string> Notes) : OutboxEvent;
