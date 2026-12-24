using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>What of a fetched history can be believed, and how it fits the one we hold. Nothing is ever worked out for a day the source does not have.</summary>
public static class StockHistory
{
    /// <summary>Two prices this close are the same level.</summary>
    private const decimal SameLevel = 0.01m;

    /// <summary>The exchange stops a share at 20% a day.</summary>
    private const decimal DailyLimit = 0.20m;

    /// <summary>Doubled or halved in one step: the days before it are in another unit or miss a corporate action.</summary>
    private const decimal LevelBreak = 2;

    private const int LongestGapInDays = 7;
    private const int MostImpossibleSteps = 3;
    private const int LongestSilenceInDays = 365;

    /// <summary>A smaller correction cannot be told from an ordinary day.</summary>
    private const decimal SmallestDoubled = 0.92m;
    private const decimal Close = 0.03m;

    /// <summary>The closes of finished days from <paramref name="from"/> on, without lone spikes and without what lies before the last break in level.</summary>
    public static IReadOnlyList<PricePoint> Clean(IReadOnlyList<PricePoint> all, DateOnly from, DateOnly today, Action<string> note)
    {
        var points = PriceCleaner.DropSpikes([.. all.Where(x => x.Day >= from && x.Day < today).OrderBy(x => x.Day)], PriceCleaner.MovingLimit, note);
        for (var i = points.Count - 1; i > 0; i--)
        {
            var step = points[i].Price / points[i - 1].Price;
            if (step is <= LevelBreak and >= 1 / LevelBreak) continue;
            note($"{i} days before {points[i].Day:yyyy-MM-dd} left out, the price went from {points[i - 1].Price:0.####} to {points[i].Price:0.####} there.");
            return points[i..];
        }

        return points;
    }

    /// <summary>Why this cannot be the history of a share at <paramref name="price"/>, or null.</summary>
    public static string? Doubt(IReadOnlyList<PricePoint> points, decimal? price, DateOnly? on)
    {
        if (points.Count == 0) return "no finished days at the source";
        if (price is null || on is null) return "no price of ours to check it with";
        var last = points.LastOrDefault(x => x.Day <= on);
        if (last == default) return $"the source starts on {points[0].Day:yyyy-MM-dd}, after our price";
        if (on.Value.DayNumber - last.Day.DayNumber > LongestSilenceInDays) return $"no trade since {last.Day:yyyy-MM-dd}";
        var steps = points.Zip(points.Skip(1)).Count(x => x.Second.Day.DayNumber - x.First.Day.DayNumber <= LongestGapInDays && Math.Abs(x.Second.Price / x.First.Price - 1) > PriceCleaner.MovingLimit);
        if (steps > MostImpossibleSteps) return $"{steps} steps of more than 30% in a day";

        // Without a bar for the day of our price, that price may be one day's move away from the last close.
        var allowed = last.Day == on ? SameLevel : DailyLimit;
        return Math.Abs(price.Value / last.Price - 1) <= allowed ? null : $"it was {last.Price:0.####} on {last.Day:yyyy-MM-dd} and our price is {price:0.####}";
    }

    /// <summary>
    /// The source sometimes lowers one day twice around a bonus issue. Such a day fits its neighbours only when the ratio is taken out again;
    /// it is left out, not repaired.
    /// </summary>
    public static IReadOnlyList<PricePoint> DropLoweredTwice(IReadOnlyList<PricePoint> points, IReadOnlyList<PriceStep> steps, Action<string> note)
    {
        List<PricePoint> kept = [.. points];
        foreach (var step in steps.Where(x => x.Ratio < SmallestDoubled))
        {
            var doubled = kept.Where((x, at) => Math.Abs(x.Day.DayNumber - step.Day.DayNumber) <= LongestGapInDays && IsLoweredTwice(kept, at, step.Ratio)).ToList();
            kept = [.. kept.Except(doubled)];
        }

        foreach (var day in points.Except(kept)) note($"price {day.Price:0.####} on {day.Day:yyyy-MM-dd} left out, the source lowered it twice.");
        return kept;
    }

    private static bool IsLoweredTwice(List<PricePoint> points, int at, decimal ratio)
    {
        if (at < 1 || at >= points.Count - 1) return false;
        var (before, now, after) = (points[at - 1].Price, points[at].Price, points[at + 1].Price);
        var middle = (before + after) / 2;
        return Math.Abs(before / after - 1) <= Close && Math.Abs(now / ratio / middle - 1) <= Close && Math.Abs(now / middle - 1) > (1 - ratio) / 2;
    }
}
