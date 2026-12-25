namespace Meezan.Domain.Services.Stocks;

/// <summary>
/// Weekly returns. Many Egyptian shares do not trade every day, and daily returns then make them look unrelated to the market.
/// A week is measured from the last price of one week to the last price of the next.
/// </summary>
public static class WeeklyReturns
{
    public const int PerYear = 52;

    /// <summary>The index is read on the very days of the share, so a share that last traded on Tuesday meets the index of Tuesday. A week without a price has no return.</summary>
    public static List<WeeklyPair> Pair(IReadOnlyList<(DateOnly Day, double Price)> prices, IReadOnlyDictionary<DateOnly, double> index)
    {
        var closes = LastOfWeeks(prices);
        var pairs = new List<WeeklyPair>();
        for (var i = 1; i < closes.Count; i++)
        {
            var (before, now) = (closes[i - 1], closes[i]);
            if (now.Week - before.Week != 1 || !index.TryGetValue(before.Day, out var from) || !index.TryGetValue(now.Day, out var to)) continue;
            pairs.Add(new(now.Week, now.Price / before.Price - 1, to / from - 1));
        }

        return pairs;
    }

    public static List<double> Of(IReadOnlyList<(DateOnly Day, double Price)> prices)
    {
        var closes = LastOfWeeks(prices);
        return [.. closes.Zip(closes.Skip(1)).Where(x => x.Second.Week - x.First.Week == 1).Select(x => x.Second.Price / x.First.Price - 1)];
    }

    private static List<(int Week, DateOnly Day, double Price)> LastOfWeeks(IReadOnlyList<(DateOnly Day, double Price)> prices) =>
        [.. prices.GroupBy(x => WeekOf(x.Day)).OrderBy(x => x.Key).Select(x => x.MaxBy(day => day.Day)).Select(x => (WeekOf(x.Day), x.Day, x.Price))];

    /// <summary>Day number 6 was a Sunday.</summary>
    private static int WeekOf(DateOnly day) => (day.DayNumber + 1) / 7;
}
