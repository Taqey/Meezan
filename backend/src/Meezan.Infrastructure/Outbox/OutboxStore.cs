using System.Data;
using Dapper;
using Meezan.Application.Common.Interfaces.Persistence.V1;

namespace Meezan.Infrastructure.Outbox;

/// <summary>
/// Claiming a message only leases it. A worker that dies leaves it unprocessed, and it comes back when the lease ends,
/// so every message is handled at least once.
/// </summary>
internal sealed class OutboxStore(ISqlConnectionFactory connections, TimeProvider time)
{
    private static readonly TimeSpan Lease = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan LongestDelay = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan KeepProcessed = TimeSpan.FromDays(7);

    public async Task<IReadOnlyList<OutboxRow>> ClaimAsync(int count, CancellationToken cancellationToken)
    {
        // Stored times are rounded to the millisecond, so a message written just now may read as slightly ahead.
        const string sql = """
            WITH due AS (
                SELECT TOP (@count) Id, Type, Payload, Attempts, AvailableAt
                FROM app.OutboxMessages WITH (ROWLOCK, UPDLOCK, READPAST)
                WHERE ProcessedAt IS NULL AND AvailableAt <= DATEADD(millisecond, 1, @now)
                ORDER BY AvailableAt, Id)
            UPDATE due SET AvailableAt = @lease, Attempts = Attempts + 1
            OUTPUT inserted.Id, inserted.Type, inserted.Payload, inserted.Attempts;
            """;
        var now = Now();
        await using var connection = await connections.OpenAsync(cancellationToken);
        var rows = await connection.QueryAsync<OutboxRow>(Command(sql, cancellationToken, ("count", count), ("now", now), ("lease", now + Lease)));
        return [.. rows.OrderBy(x => x.Id)];
    }

    public Task MarkProcessedAsync(long id, CancellationToken cancellationToken) =>
        ExecuteAsync("UPDATE app.OutboxMessages SET ProcessedAt = @now, LastError = NULL WHERE Id = @id", cancellationToken, ("id", id), ("now", Now()));

    public Task MarkFailedAsync(OutboxRow row, string error, CancellationToken cancellationToken)
    {
        var delay = TimeSpan.FromSeconds(Math.Min(Math.Pow(2, Math.Min(row.Attempts, 20)), LongestDelay.TotalSeconds));
        return ExecuteAsync("UPDATE app.OutboxMessages SET AvailableAt = @next, LastError = @error WHERE Id = @id", cancellationToken,
            ("id", row.Id), ("next", Now() + delay), ("error", error[..Math.Min(error.Length, 1000)]));
    }

    public Task DeleteOldAsync(CancellationToken cancellationToken) =>
        ExecuteAsync("DELETE TOP (5000) FROM app.OutboxMessages WHERE ProcessedAt < @before", cancellationToken, ("before", Now() - KeepProcessed));

    private DateTime Now() => time.GetUtcNow().UtcDateTime;

    private async Task ExecuteAsync(string sql, CancellationToken cancellationToken, params (string Name, object Value)[] values)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await connection.ExecuteAsync(Command(sql, cancellationToken, values));
    }

    private static CommandDefinition Command(string sql, CancellationToken cancellationToken, params (string Name, object Value)[] values)
    {
        var parameters = new DynamicParameters();
        foreach (var (name, value) in values) parameters.Add(name, value, value is DateTime ? DbType.DateTime2 : null);
        return new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);
    }
}
