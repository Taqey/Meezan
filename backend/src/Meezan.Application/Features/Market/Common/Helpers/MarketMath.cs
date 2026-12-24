using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Domain.Money.Rules;

namespace Meezan.Application.Features.Market.Common.Helpers;

public static class MarketMath
{
    private const int MinForMedian = 5;

    /// <summary>Today's change of a group, each stock weighing its market value.</summary>
    public static decimal? WeightedChange(IReadOnlyCollection<StockCard> stocks)
    {
        var total = stocks.Sum(s => s.MarketCap ?? 0);
        return total > 0 ? Rounding.Money(stocks.Sum(s => (s.MarketCap ?? 0) * (s.ChangePct ?? 0)) / total) : null;
    }

    /// <summary>Null with fewer than five positive values: the middle of a few says nothing.</summary>
    public static decimal? Median(IEnumerable<decimal?> values)
    {
        var sorted = values.Where(v => v is > 0).Select(v => v!.Value).Order().ToList();
        if (sorted.Count < MinForMedian) return null;
        var middle = sorted.Count / 2;
        return Rounding.Money(sorted.Count % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2);
    }
}
