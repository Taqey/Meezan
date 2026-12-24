using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Domain.Services.Funds;

/// <summary>Everything about a fund that follows from its daily prices. One rule, so the page, the list, the ranking and the chart always agree.</summary>
public static class FundNumbers
{
    /// <summary>A step from a price older than this is not a daily change, and is not shown as one.</summary>
    private const int LongestStepDays = 10;

    /// <summary>For a fund older than this year, a first price this long after it began is only where our prices start.</summary>
    private const int LateStartDays = 60;

    /// <param name="days">Oldest first.</param>
    /// <param name="startedOn">When the fund began, if known.</param>
    public static void Refresh(FundPerformance fund, IReadOnlyList<DateOnly> days, IReadOnlyList<decimal> values, DateTime now, DateOnly? startedOn = null)
    {
        if (days.Count == 0) return;
        (fund.Price, fund.PriceOn, fund.UpdatedAt) = (values[^1], days[^1], now);
        fund.ChangePct = days.Count < 2 || days[^1].DayNumber - days[^2].DayNumber > LongestStepDays ? null : decimal.Round((values[^1] / values[^2] - 1) * 100, 2, MidpointRounding.AwayFromZero);
        (fund.ReturnYtd, fund.Return3M, fund.Return6M) = (Over(ChartSpan.ThisYear, days, values) ?? SinceFirst(days, values, startedOn), OverThreeMonths(days, values), Over(ChartSpan.SixMonths, days, values));
        if (Over(ChartSpan.Year, days, values) is { } year) (fund.Return1Y, fund.Return1YSource) = (year, ReturnSource.History);
        if (Over(ChartSpan.ThreeYears, days, values) is { } three) (fund.Return3Y, fund.Return3YSource) = (three, ReturnSource.History);
        fund.Score = FairScore(Over(ChartSpan.ThisYear, days, values), fund.Return3Y, fund.Consistency, fund.Volatility);
    }

    /// <summary>What the chart of that range shows, or null when the prices do not reach back far enough.</summary>
    public static decimal? Over(ChartSpan span, IReadOnlyList<DateOnly> days, IReadOnlyList<decimal> values) =>
        days.Count > 1 && PriceChart.Offered(days[0], days[^2], days[^1]).Contains(span) ? PriceChart.Build(span, days, values)?.ChangePct : null;

    /// <summary>For a fund that began inside the year. An old fund whose prices we only started to keep has no return of this year. The rank does not count it, so a good first month never wins.</summary>
    private static decimal? SinceFirst(IReadOnlyList<DateOnly> days, IReadOnlyList<decimal> values, DateOnly? startedOn) =>
        days.Count > 1 && (startedOn is not { } start || start.Year == days[^1].Year || days[0].DayNumber - start.DayNumber <= LateStartDays) && days[0].Year == days[^1].Year ? decimal.Round((values[^1] / values[0] - 1) * 100, 1, MidpointRounding.AwayFromZero) : null;

    /// <summary>The chart has no such range, so it is counted here the same way: from the first price inside the three months.</summary>
    private static decimal? OverThreeMonths(IReadOnlyList<DateOnly> days, IReadOnlyList<decimal> values)
    {
        var from = days[^1].AddMonths(-3);
        if (days[0] > from) return null;
        var start = 0;
        while (days[start] < from) start++;
        return start == days.Count - 1 ? null : decimal.Round((values[^1] / values[start] - 1) * 100, 1, MidpointRounding.AwayFromZero);
    }

    /// <summary>This year + three years ÷ 3 + consistency − volatility. A fund too young for three years earns nothing for them, so one lucky month never wins.</summary>
    public static decimal? FairScore(decimal? thisYear, decimal? threeYears, decimal? consistency, decimal? volatility) =>
        thisYear is { } year && consistency is { } steady && volatility is { } swing ? year + (threeYears ?? 0) / 3 + steady - swing : null;
}
