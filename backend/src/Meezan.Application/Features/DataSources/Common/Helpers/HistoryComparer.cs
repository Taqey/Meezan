using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>
/// Puts our closes beside those of the source, day by day. When a company gives bonus shares the source lowers every older price by one ratio,
/// so the ratio between the two is flat and then steps to 1. Nothing here changes a price.
/// </summary>
public static class HistoryComparer
{
    /// <summary>Two prices this close are the same level.</summary>
    private const decimal SameLevel = 0.01m;

    /// <summary>A little over the 20% a share may move in a day.</summary>
    private const decimal DailyLimit = 0.205m;

    /// <summary>More days than this without a level, and there is no pattern.</summary>
    private const decimal MostOffLevel = 0.05m;

    private const int Window = 8;
    private const int FewestDays = 3;
    private const decimal MostOfWindow = 0.7m;
    private const int LongestGapInDays = 7;

    /// <summary>A source that begins this much later than ours would lose days we have.</summary>
    private const int LateStartInDays = 14;

    /// <summary>Corrected prices have a long tail; prices as they were traded have at most three decimals.</summary>
    private const int TradedDecimals = 3;

    public static StockGapsResult Compare(IReadOnlyList<PricePoint> ours, IReadOnlyList<PricePoint> theirs)
    {
        if (ours.Count == 0) return new(HistoryVerdict.Same, theirs, [], [], [], []);
        var shared = Shared(ours, theirs);
        if (shared.Count == 0) return new(HistoryVerdict.NoPattern, [], theirs, [], [], []);

        var levels = Levels(shared);
        var different = levels.SelectMany(level => shared[level.Start..level.End].Where(x => !IsNear(x.Ratio, level.Ratio)).Select(x => new PriceDifference(x.Day, decimal.Round(x.Ratio / level.Ratio, 4)))).ToList();
        var breaks = Breaks(ours, theirs);
        var steps = Steps(shared, levels, theirs);
        var verdict =
            different.Count > shared.Count * MostOffLevel ? HistoryVerdict.NoPattern
            : levels.All(x => IsNear(x.Ratio, 1)) ? HistoryVerdict.Same
            : breaks.Count > 0 || theirs[0].Day.DayNumber - ours[0].Day.DayNumber > LateStartInDays ? HistoryVerdict.SourceBroken
            : HistoryVerdict.Stepped;
        var (missing, other) = Missing(ours, theirs);
        return new(verdict, missing, other, steps, different, breaks);
    }

    /// <summary>Days in both. A day where ours only repeats the day before while the source moved says nothing about the level.</summary>
    private static List<(DateOnly Day, decimal Ratio)> Shared(IReadOnlyList<PricePoint> ours, IReadOnlyList<PricePoint> theirs)
    {
        var source = theirs.ToDictionary(x => x.Day, x => x.Price);
        var shared = new List<(DateOnly, decimal)>();
        decimal? lastSource = null;
        for (var i = 0; i < ours.Count; i++)
        {
            if (!source.TryGetValue(ours[i].Day, out var price)) continue;
            var isRepeated = i > 0 && ours[i].Price == ours[i - 1].Price && lastSource is { } last && last != price;
            lastSource = price;
            if (!isRepeated) shared.Add((ours[i].Day, price / ours[i].Price));
        }

        return shared;
    }

    private static List<(int Start, int End, decimal Ratio)> Levels(List<(DateOnly Day, decimal Ratio)> shared)
    {
        var levels = new List<(int, int, decimal)>();
        var (start, level) = (0, Median(shared, 0));
        for (var i = 1; i < shared.Count; i++)
        {
            if (IsNear(shared[i].Ratio, level)) continue;
            var next = Median(shared, i);
            if (IsNear(next, level) || !IsNear(shared[i].Ratio, next) || !Holds(shared, i, next)) continue;
            levels.Add((start, i, level));
            (start, level) = (i, next);
        }

        levels.Add((start, shared.Count, level));
        return levels;
    }

    /// <summary>A new level needs a few days, except at the end: the newest prices of the source are never corrected, so a ratio of 1 there is a level.</summary>
    private static bool Holds(List<(DateOnly Day, decimal Ratio)> shared, int at, decimal level)
    {
        var days = shared.Skip(at).Take(Window).ToList();
        var near = days.Count(x => IsNear(x.Ratio, level));
        return days.Count < FewestDays ? near == days.Count && IsNear(level, 1) : near >= Math.Max(FewestDays, days.Count * MostOfWindow);
    }

    private static List<PriceStep> Steps(List<(DateOnly Day, decimal Ratio)> shared, List<(int Start, int End, decimal Ratio)> levels, IReadOnlyList<PricePoint> theirs)
    {
        var steps = new List<PriceStep>();
        for (var i = 1; i < levels.Count; i++)
        {
            var (last, first) = (shared[levels[i].Start - 1].Day, shared[levels[i].Start].Day);
            var between = theirs.Where(x => x.Day >= last && x.Day <= first).ToList();
            var traded = between.Count > 2 ? FirstTraded(between) : null;
            steps.Add(new(traded ?? first, decimal.Round(levels[i - 1].Ratio / levels[i].Ratio, 4), between.Count > 2 && traded is null));
        }

        // Everything we hold moved, and the new level is on days we do not have yet.
        var after = theirs.Where(x => x.Day >= shared[^1].Day).ToList();
        if (IsNear(levels[^1].Ratio, 1) || after.Count < 2) return steps;
        var day = after.Count > 2 ? FirstTraded(after) : null;
        steps.Add(new(day ?? after[1].Day, decimal.Round(levels[^1].Ratio, 4), after.Count > 2 && day is null));
        return steps;
    }

    /// <summary>The first day of the source as it was traded, when the days before it are corrected ones.</summary>
    private static DateOnly? FirstTraded(List<PricePoint> days)
    {
        var at = days.FindLastIndex(x => decimal.Round(x.Price, TradedDecimals) != x.Price) + 1;
        return at > 0 && at < days.Count ? days[at].Day : null;
    }

    private static List<DateOnly> Breaks(IReadOnlyList<PricePoint> ours, IReadOnlyList<PricePoint> theirs)
    {
        var moves = ours.Zip(ours.Skip(1)).ToDictionary(x => x.Second.Day, x => x.Second.Price / x.First.Price);
        return [.. theirs.Zip(theirs.Skip(1))
            .Where(x => x.Second.Day.DayNumber - x.First.Day.DayNumber <= LongestGapInDays && Math.Abs(x.Second.Price / x.First.Price - 1) > DailyLimit)
            .Where(x => !moves.TryGetValue(x.Second.Day, out var move) || Math.Abs(move - x.Second.Price / x.First.Price) > 0.05m)
            .Select(x => x.Second.Day)];
    }

    /// <summary>A missing day is added only where the nearest shared days on both sides agree.</summary>
    private static (List<PricePoint> Missing, List<PricePoint> OtherLevel) Missing(IReadOnlyList<PricePoint> ours, IReadOnlyList<PricePoint> theirs)
    {
        var held = ours.ToDictionary(x => x.Day, x => x.Price);
        var (missing, other) = (new List<PricePoint>(), new List<PricePoint>());
        var agrees = theirs.Select(x => held.TryGetValue(x.Day, out var price) ? IsNear(x.Price, price) : (bool?)null).ToList();
        var before = Nearest(agrees);
        var after = Enumerable.Reverse(Nearest([.. Enumerable.Reverse(agrees)])).ToList();
        for (var i = 0; i < theirs.Count; i++)
        {
            if (agrees[i] is null) ((before[i] ?? after[i]) == true && (after[i] ?? before[i]) == true ? missing : other).Add(theirs[i]);
        }

        return (missing, other);
    }

    private static List<bool?> Nearest(IReadOnlyList<bool?> agrees)
    {
        bool? last = null;
        return [.. agrees.Select(x => last = x ?? last)];
    }

    private static decimal Median(List<(DateOnly Day, decimal Ratio)> shared, int from)
    {
        var ratios = shared.Skip(from).Take(Window).Select(x => x.Ratio).Order().ToList();
        return ratios[ratios.Count / 2];
    }

    private static bool IsNear(decimal ratio, decimal other) => Math.Abs(ratio / other - 1) <= SameLevel;
}
