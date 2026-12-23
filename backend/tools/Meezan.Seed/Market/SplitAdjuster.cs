using Meezan.Application.Common.Interfaces.Persistence.V1;

namespace Meezan.Seed.Market;

/// <summary>
/// The exchange stops a share at 20% a day, so a bigger drop that stays is a split or a bonus issue. A rise has another cause and is left as a real move.
/// Earlier prices are scaled to the new level; the latest price never changes.
/// </summary>
public static class SplitAdjuster
{
    public const decimal SmallestAction = 0.25m;
    private const int LongestGapInDays = 7;
    private const int DaysToReverse = 5;
    private const decimal BackWithin = 0.10m;

    /// <summary>New listings trade without the usual limit at first.</summary>
    private const int FreeDaysAfterListing = 5;

    public static (List<PricePoint> Points, List<SplitAdjustment> Adjustments) Adjust(IReadOnlyList<PricePoint> points)
    {
        var adjusted = new List<PricePoint>(points);
        var adjustments = new List<SplitAdjustment>();
        var factor = 1m;
        for (var i = points.Count - 1; i > 0; i--)
        {
            if (IsAction(points, i))
            {
                var ratio = points[i].Price / points[i - 1].Price;
                factor *= ratio;
                adjustments.Add(new SplitAdjustment(points[i].Day, points[i - 1].Price, points[i].Price, decimal.Round(ratio, 6)));
            }

            adjusted[i - 1] = points[i - 1] with { Price = decimal.Round(points[i - 1].Price * factor, 6) };
        }

        adjustments.Reverse();
        return (adjusted, adjustments);
    }

    private static bool IsNear(PricePoint point, PricePoint level) => Math.Abs(point.Price / level.Price - 1) <= BackWithin;

    /// <summary>Neither the start of a spike (it comes back soon) nor its end (it was here a few days ago).</summary>
    private static bool IsAction(IReadOnlyList<PricePoint> points, int at)
    {
        var (before, now) = (points[at - 1], points[at]);
        return at >= FreeDaysAfterListing
            && now.Price / before.Price < 1 - SmallestAction
            && now.Day.DayNumber - before.Day.DayNumber <= LongestGapInDays
            && !points.Skip(at + 1).Take(DaysToReverse).Any(x => IsNear(x, before))
            && !points.Take(at - 1).TakeLast(DaysToReverse).Any(x => IsNear(x, now));
    }
}
