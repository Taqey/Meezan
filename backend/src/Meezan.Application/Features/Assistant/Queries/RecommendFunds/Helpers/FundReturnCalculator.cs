using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;

public static class FundReturnCalculator
{
    public static decimal? ComputeYtdReturn(
        IReadOnlyList<FundPriceHistory> hist,
        DateTime? latestDate,
        decimal? latestPrice)
    {
        if (hist.Count < 2 || !latestDate.HasValue || !latestPrice.HasValue || latestPrice.Value <= 0)
            return null;

        var targetYear = latestDate.Value.Year;
        var prevYearEnd = hist.LastOrDefault(h => h.Date.Year < targetYear);
        var basePoint = prevYearEnd ?? hist.FirstOrDefault(h => h.Date.Year == targetYear);
        if (basePoint is null || basePoint.Price <= 0 || basePoint.Date >= latestDate.Value)
            return null;

        return Math.Round(((latestPrice.Value - basePoint.Price) / basePoint.Price) * 100m, 1);
    }

    public static decimal? ComputeReturnSince(
        IReadOnlyList<FundPriceHistory> hist,
        DateTime startDate,
        decimal? latestPrice)
    {
        if (hist.Count < 2 || !latestPrice.HasValue || latestPrice.Value <= 0)
            return null;

        var startPoint = hist.FirstOrDefault(h => h.Date.Date >= startDate)
                      ?? hist.LastOrDefault(h => h.Date.Date >= startDate.AddDays(-14));

        if (startPoint is null || startPoint.Price <= 0 || startPoint.Date.Date >= hist[^1].Date.Date)
            return null;

        return Math.Round(((latestPrice.Value - startPoint.Price) / startPoint.Price) * 100m, 1);
    }
}
