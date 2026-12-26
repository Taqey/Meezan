using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Funds;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>Inspects a fund's stored NAV history for missing dates and stale gaps.</summary>
public static class FundGapCheck
{
    private const int LookbackDays = 365;
    private const int StaleThresholdDays = 5;
    private const int InternalGapThresholdDays = 10;

    public static async Task<FundGapAnalysis> InspectAsync(
        Fund fund,
        DateOnly today,
        IPriceSeriesReadService prices,
        IPriceGaps gaps,
        CancellationToken cancellationToken)
    {
        var history = await prices.ReadAsync(PriceSeriesKind.Fund, fund.Code, today.AddDays(-LookbackDays), today, cancellationToken);

        PricePoint? missingFromPerformance = null;
        if (fund.Performance is { Price: > 0 } perf && perf.PriceOn <= today)
        {
            var perfPoint = new PricePoint(perf.PriceOn, perf.Price);
            var perfDiff = await gaps.CompareAsync(fund.Code, [perfPoint], cancellationToken);
            missingFromPerformance = perfDiff.Missing.FirstOrDefault();
        }

        var internalGaps = 0;
        for (var i = 1; i < history.Count; i++)
        {
            if (history[i].Day.DayNumber - history[i - 1].Day.DayNumber > InternalGapThresholdDays)
                internalGaps++;
        }

        var latestDay = history.Count > 0 ? history[^1].Day : (DateOnly?)null;
        var isStale = latestDay is null || today.DayNumber - latestDay.Value.DayNumber >= StaleThresholdDays;
        return new FundGapAnalysis(missingFromPerformance, internalGaps, isStale || internalGaps > 0);
    }
}
