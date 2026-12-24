using Meezan.Application.Common.Interfaces.Persistence.V1;

namespace Meezan.Application.V1.Admin.Sync.Helpers;

public static class FundHistory
{
    private static readonly string[] SteadyKinds = ["money_market", "fixed_income", "fixed_income_usd"];

    /// <summary>Fixes prices sent in piasters and drops the ones that cannot be real.</summary>
    public static IReadOnlyList<PricePoint> Clean(IReadOnlyList<PricePoint> points, decimal? current, string? kind, Action<string> note)
    {
        if (points.Count == 0) return points;
        var limit = SteadyKinds.Contains(kind?.ToLowerInvariant()) ? PriceCleaner.SteadyLimit : PriceCleaner.MovingLimit;
        return PriceCleaner.DropSpikes(PriceCleaner.FixUnits(points, current ?? points[^1].Price, note), limit, note);
    }
}
