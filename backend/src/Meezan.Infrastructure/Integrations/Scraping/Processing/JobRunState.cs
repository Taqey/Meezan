using Meezan.Application.Common.Interfaces.Integrations;

namespace Meezan.Infrastructure.Integrations.Scraping.Processing;

internal sealed class JobRunState
{
    private const int MinItemsForEstimate = 5;

    public string JobKey { get; }
    public ScrapeRunStatus Status { get; set; } = ScrapeRunStatus.NotRunning;
    public string? TriggeredBy { get; set; }
    public int TotalItems { get; set; }
    public int ProcessedCount { get; set; }
    public int SucceededCount { get; set; }
    public int FailedCount { get; set; }
    public string? CurrentItem { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public string? ErrorReason { get; set; }

    public JobRunState(string jobKey)
    {
        JobKey = jobKey;
    }

    public ScrapeProgressSnapshot ToSnapshot()
    {
        var now = DateTime.UtcNow;
        var elapsedSec = StartedAt.HasValue
            ? (FinishedAt.HasValue ? FinishedAt.Value - StartedAt.Value : now - StartedAt.Value).TotalSeconds
            : 0.0;

        var pct = TotalItems > 0
            ? Math.Round(ProcessedCount / (double)TotalItems * 100.0, 1)
            : (Status == ScrapeRunStatus.Completed ? 100.0 : 0.0);

        double? etaSeconds = null;
        if (Status is ScrapeRunStatus.Running or ScrapeRunStatus.Committing &&
            ProcessedCount >= MinItemsForEstimate && elapsedSec > 0 && TotalItems > ProcessedCount)
        {
            var avgPerItem = elapsedSec / ProcessedCount;
            etaSeconds = Math.Round(avgPerItem * (TotalItems - ProcessedCount), 0);
        }

        return new ScrapeProgressSnapshot(
            Status: Status,
            TriggeredBy: TriggeredBy,
            TotalStocks: TotalItems,
            ProcessedCount: ProcessedCount,
            SucceededCount: SucceededCount,
            FailedCount: FailedCount,
            PercentComplete: pct,
            CurrentStockTicker: CurrentItem,
            StartedAt: StartedAt,
            ElapsedSeconds: Math.Round(elapsedSec, 1),
            EstimatedSecondsRemaining: etaSeconds,
            JobKey: JobKey,
            FinishedAt: FinishedAt,
            ErrorReason: ErrorReason);
    }
}
