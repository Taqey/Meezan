using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Admin.Sync.Helpers;

namespace Meezan.Seed.Market;

/// <summary>
/// The source's current price has no date. In the download of 23 December it was the price of 25 to 27 October for 158 of 166 funds,
/// older than the last day of the history, so it is only a check of the unit and never a new day.
/// </summary>
public static class FundPrices
{
    public static List<PricePoint> Clean(IReadOnlyList<PricePoint> raw, decimal current, bool mixesUnits, bool isSteady, Action<string> report)
    {
        var points = mixesUnits ? PriceCleaner.FixUnits(raw, current, report) : raw;
        var clean = PriceCleaner.DropSpikes(points, isSteady ? PriceCleaner.SteadyLimit : PriceCleaner.MovingLimit, report);
        PriceCleaner.ReportUnexplained(clean, PriceCleaner.MovingLimit, report);
        return clean;
    }
}
