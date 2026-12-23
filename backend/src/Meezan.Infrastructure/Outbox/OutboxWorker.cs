using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Outbox;

internal sealed class OutboxWorker(OutboxStore store, OutboxHandler handler, OutboxSignal signal, TimeProvider time, ILogger<OutboxWorker> logger) : BackgroundService
{
    private const int BatchSize = 20;
    private static readonly TimeSpan PollEvery = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan CleanEvery = TimeSpan.FromHours(1);
    private DateTimeOffset _nextCleaning = DateTimeOffset.MinValue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var handled = await RunOnceAsync(stoppingToken);
                await CleanAsync(stoppingToken);
                if (handled < BatchSize) await signal.WaitAsync(PollEvery, stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning("The outbox could not be read ({Error}).", exception.GetType().Name);
                await Task.Delay(PollEvery, stoppingToken);
            }
        }
    }

    private async Task<int> RunOnceAsync(CancellationToken cancellationToken)
    {
        var rows = await store.ClaimAsync(BatchSize, cancellationToken);
        foreach (var row in rows)
        {
            try
            {
                await handler.HandleAsync(row, cancellationToken);
                await store.MarkProcessedAsync(row.Id, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning("Outbox message {Id} ({Type}) failed on attempt {Attempt}: {Error}", row.Id, row.Type, row.Attempts, exception.GetType().Name);
                await store.MarkFailedAsync(row, $"{exception.GetType().Name}: {exception.Message}", cancellationToken);
            }
        }

        return rows.Count;
    }

    private async Task CleanAsync(CancellationToken cancellationToken)
    {
        if (time.GetUtcNow() < _nextCleaning) return;
        await store.DeleteOldAsync(cancellationToken);
        _nextCleaning = time.GetUtcNow() + CleanEvery;
    }
}
