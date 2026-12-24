using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class FundHistory
{
    private static readonly string[] SteadyKinds = ["money_market", "fixed_income", "fixed_income_usd"];

    /// <summary>Fixes prices sent in piasters and drops the ones that cannot be real: lone spikes and days that have not come.</summary>
    public static IReadOnlyList<PricePoint> Clean(IReadOnlyList<PricePoint> all, DateOnly today, decimal? current, string? kind, Action<string> note)
    {
        var points = all.Where(p => p.Day <= today).ToList();
        if (points.Count == 0) return points;
        var limit = SteadyKinds.Contains(kind?.ToLowerInvariant()) ? PriceCleaner.SteadyLimit : PriceCleaner.MovingLimit;
        return PriceCleaner.DropSpikes(PriceCleaner.FixUnits(points, current ?? points[^1].Price, note), limit, note);
    }
}
