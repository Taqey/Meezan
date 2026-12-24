using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Domain.Services.Funds;

/// <summary>Everything about a fund that follows from its daily prices. One rule, so the page, the list, the ranking and the chart always agree.</summary>
public static class FundNumbers
{
    /// <param name="days">Oldest first.</param>
    public static void Refresh(FundPerformance fund, IReadOnlyList<DateOnly> days, IReadOnlyList<decimal> values, DateTime now)
    {
        if (days.Count == 0) return;
        (fund.Price, fund.PriceOn, fund.UpdatedAt) = (values[^1], days[^1], now);
        fund.ChangePct = days.Count < 2 ? null : decimal.Round((values[^1] / values[^2] - 1) * 100, 2, MidpointRounding.AwayFromZero);
        if (Over(ChartSpan.Year, days, values) is { } year) (fund.Return1Y, fund.Return1YSource) = (year, ReturnSource.History);
        if (Over(ChartSpan.ThreeYears, days, values) is { } three) (fund.Return3Y, fund.Return3YSource) = (three, ReturnSource.History);
        fund.Score = FairScore(Over(ChartSpan.ThisYear, days, values), fund.Return3Y, fund.Consistency, fund.Volatility);
    }

    /// <summary>What the chart of that range shows, or null when the prices do not reach back far enough.</summary>
    public static decimal? Over(ChartSpan span, IReadOnlyList<DateOnly> days, IReadOnlyList<decimal> values) =>
        days.Count > 1 && PriceChart.Offered(days[0], days[^1]).Contains(span) ? PriceChart.Build(span, days, values)?.ChangePct : null;

    /// <summary>This year + three years ÷ 3 + consistency − volatility. A fund too young for three years earns nothing for them, so one lucky month never wins.</summary>
    public static decimal? FairScore(decimal? thisYear, decimal? threeYears, decimal? consistency, decimal? volatility) =>
        thisYear is { } year && consistency is { } steady && volatility is { } swing ? year + (threeYears ?? 0) / 3 + steady - swing : null;
}
