using Meezan.Application.Common.Interfaces.Persistence.V1;

namespace Meezan.Application.V1.Admin.Sync.Helpers;

/// <summary>Removes what cannot be a real price, and nothing else: a level that stays is a split or a payout, not a mistake.</summary>
public static class PriceCleaner
{
    /// <summary>Equity, gold and balanced funds, and shares.</summary>
    public const decimal MovingLimit = 0.30m;

    /// <summary>Money market and fixed income.</summary>
    public const decimal SteadyLimit = 0.03m;

    private const int LongestSpike = 5;
    private const decimal PiastersPerPound = 100;

    /// <summary>A step this many times the usual one is suspicious; smaller ones are the fund's own rhythm.</summary>
    private const decimal UnusualStep = 10;
    private const int Neighbours = 10;

    /// <summary>Divides by 100 the prices that are about 100 times the current one.</summary>
    public static List<PricePoint> FixUnits(IReadOnlyList<PricePoint> points, decimal current, Action<string> report)
    {
        var tooHigh = points.Count(IsPiasters);
        if (tooHigh > 0) report($"{tooHigh} of {points.Count} prices were 100 times too high and were divided by 100.");
        return [.. points.Select(x => IsPiasters(x) ? x with { Price = x.Price / PiastersPerPound } : x)];

        bool IsPiasters(PricePoint point) => point.Price / current > PiastersPerPound / 4;
    }

    /// <summary>
    /// Drops up to five prices in a row that jump past <paramref name="limit"/> and then come back to where they were,
    /// and a first price that nothing after it agrees with.
    /// </summary>
    public static List<PricePoint> DropSpikes(IReadOnlyList<PricePoint> points, decimal limit, Action<string> report)
    {
        var kept = new List<PricePoint>(points.Count);
        var start = StartsWithSpike(points) ? 1 : 0;
        if (start == 1) Report(points[0], points[1].Price);
        for (var i = start; i < points.Count; i++)
        {
            if (kept.Count > 0 && Change(points[i].Price, kept[^1].Price) > limit && Change(points[i].Price, kept[^1].Price) > LocalLimit(points, i, limit))
            {
                var back = FindReturn(points, i, kept[^1].Price, LocalLimit(points, i, limit) / 3);
                for (; i < back; i++) Report(points[i], kept[^1].Price);
            }

            kept.Add(points[i]);
        }

        return kept;

        void Report(PricePoint point, decimal expected) => report($"price {point.Price:0.####} on {point.Day:yyyy-MM-dd} dropped, its neighbours are near {expected:0.####}.");
    }

    /// <summary>What is still a jump after all corrections, so a person can look at it.</summary>
    public static int ReportUnexplained(IReadOnlyList<PricePoint> points, decimal limit, Action<string> report)
    {
        var found = 0;
        for (var i = 1; i < points.Count; i++)
        {
            var (before, now) = (points[i - 1], points[i]);
            if (Change(now.Price, before.Price) <= limit) continue;
            found++;
            report($"REVIEW: unexplained {(now.Price > before.Price ? "rise" : "drop")} from {before.Price:0.####} on {before.Day:yyyy-MM-dd} to {now.Price:0.####} on {now.Day:yyyy-MM-dd}, kept as it is.");
        }

        return found;
    }

    /// <summary>The first price that is back near the old one, or the same place when none is.</summary>
    private static int FindReturn(IReadOnlyList<PricePoint> points, int at, decimal before, decimal tolerance)
    {
        for (var next = at + 1; next < points.Count && next <= at + LongestSpike; next++)
        {
            if (Change(points[next].Price, before) <= tolerance) return next;
        }

        return at;
    }

    private static bool StartsWithSpike(IReadOnlyList<PricePoint> points) =>
        points.Count > LongestSpike
        && points[0].Price / points[1].Price is > 3 or < 1m / 3
        && points.Skip(2).Take(LongestSpike - 1).All(x => Change(x.Price, points[1].Price) < MovingLimit);

    /// <summary>A fund may be calm in one year and lively in another, so its rhythm is taken from the prices around the day.</summary>
    private static decimal LocalLimit(IReadOnlyList<PricePoint> points, int at, decimal limit)
    {
        var (first, last) = (Math.Max(1, at - Neighbours), Math.Min(points.Count - 1, at + Neighbours));
        var steps = Enumerable.Range(first, last - first + 1).Select(i => Change(points[i].Price, points[i - 1].Price)).Order().ToList();
        return Math.Clamp(steps[steps.Count / 2] * UnusualStep, limit, Math.Max(limit, MovingLimit));
    }

    private static decimal Change(decimal price, decimal before) => Math.Abs(price / before - 1);
}
