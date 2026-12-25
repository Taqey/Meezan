namespace Meezan.Domain.Services.Stocks;

/// <summary>How closely shares move together.</summary>
public static class Correlation
{
    private const int MinShared = 52;

    /// <summary>The constant correlation model has no answer for shares that are one and the same.</summary>
    private const double Most = 0.95;

    /// <summary>The plain average over every pair, each on the weeks both have. Never under zero.</summary>
    public static double Average(IReadOnlyList<IReadOnlyList<WeeklyPair>> stocks)
    {
        var found = new List<double>();
        for (var i = 0; i < stocks.Count; i++)
        {
            for (var j = i + 1; j < stocks.Count; j++)
            {
                if (Of(stocks[i], stocks[j]) is { } value) found.Add(value);
            }
        }

        return found.Count == 0 ? 0 : Math.Clamp(found.Average(), 0, Most);
    }

    private static double? Of(IReadOnlyList<WeeklyPair> first, IReadOnlyList<WeeklyPair> second)
    {
        var other = second.ToDictionary(x => x.Week, x => x.Own);
        var shared = first.Where(x => other.ContainsKey(x.Week)).Select(x => (A: x.Own, B: other[x.Week])).ToList();
        if (shared.Count < MinShared) return null;
        var (a, b) = (shared.Average(x => x.A), shared.Average(x => x.B));
        var (own, theirs) = (shared.Sum(x => (x.A - a) * (x.A - a)), shared.Sum(x => (x.B - b) * (x.B - b)));
        return own > 0 && theirs > 0 ? shared.Sum(x => (x.A - a) * (x.B - b)) / Math.Sqrt(own * theirs) : null;
    }
}
