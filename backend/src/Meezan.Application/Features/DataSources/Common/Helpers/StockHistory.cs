using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>What of a fetched history can be believed, and how it fits the one we hold. Nothing is ever worked out for a day the source does not have.</summary>
public static class StockHistory
{
    /// <summary>Two prices this close are the same level.</summary>
    private const decimal SameLevel = 0.01m;

    /// <summary>The closes of finished days without lone spikes.</summary>
    public static IReadOnlyList<PricePoint> Clean(IReadOnlyList<PricePoint> all, DateOnly today, Action<string> note) =>
        PriceCleaner.DropSpikes([.. all.Where(x => x.Day < today).OrderBy(x => x.Day)], PriceCleaner.MovingLimit, note);

    /// <summary>Why this cannot be the history of a share at <paramref name="price"/>, or null. A share that did not trade keeps its last close.</summary>
    public static string? Doubt(IReadOnlyList<PricePoint> points, decimal? price, DateOnly? on)
    {
        if (points.Count == 0) return "no finished days at the source";
        if (price is null || on is null) return "no price of ours to check it with";
        var last = points.LastOrDefault(x => x.Day <= on);
        if (last == default) return $"the source starts on {points[0].Day:yyyy-MM-dd}, after our price";
        return IsNear(last.Price, price.Value) ? null : $"it was {last.Price:0.####} on {last.Day:yyyy-MM-dd} and our price is {price:0.####}";
    }

    public static StockGapsResult Compare(IReadOnlyList<PricePoint> ours, IReadOnlyList<PricePoint> theirs)
    {
        var held = ours.ToDictionary(x => x.Day, x => x.Price);
        if (held.Count == 0) return new(theirs, [], []);
        var (missing, different, other) = (new List<PricePoint>(), new List<PricePoint>(), new List<PricePoint>());
        var agrees = theirs.Select(x => held.TryGetValue(x.Day, out var price) ? IsNear(x.Price, price) : (bool?)null).ToList();
        var before = Neighbours(agrees);
        var after = Enumerable.Reverse(Neighbours([.. Enumerable.Reverse(agrees)])).ToList();
        for (var i = 0; i < theirs.Count; i++)
        {
            if (agrees[i] == false) different.Add(theirs[i]);
            else if (agrees[i] is null) (IsSameLevel(before[i], after[i]) ? missing : other).Add(theirs[i]);
        }

        return new(missing, different, other);
    }

    /// <summary>For each day, whether the nearest shared day so far agrees. Null when there is none yet.</summary>
    private static List<bool?> Neighbours(IReadOnlyList<bool?> agrees)
    {
        bool? last = null;
        return [.. agrees.Select(x => last = x ?? last)];
    }

    private static bool IsSameLevel(bool? before, bool? after) => (before ?? after) == true && (after ?? before) == true;

    private static bool IsNear(decimal price, decimal other) => Math.Abs(price / other - 1) <= SameLevel;
}
