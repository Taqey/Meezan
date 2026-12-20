using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Features.Scraping.DTOs;

namespace Meezan.Application.Features.Scraping.Queries.GetScrapeStatus.Helpers;

public static class ScrapeStatusSnapshotMapper
{
    public static LiveProgressInfoDto MapLive(ScrapeProgressSnapshot s) => new(
        TriggeredBy: s.TriggeredBy,
        TotalStocks: s.TotalStocks,
        ProcessedCount: s.ProcessedCount,
        SucceededCount: s.SucceededCount,
        FailedCount: s.FailedCount,
        PercentComplete: s.PercentComplete,
        CurrentStockTicker: s.CurrentStockTicker,
        StartedAt: s.StartedAt,
        ElapsedSeconds: s.ElapsedSeconds,
        EstimatedSecondsRemaining: s.EstimatedSecondsRemaining,
        JobKey: s.JobKey
    );
}
