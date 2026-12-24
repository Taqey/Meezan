using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Seed.Market;

/// <summary>
/// The source's current price has no date. In the download of 23 December it was the price of 25 to 27 October for 158 of 166 funds,
/// older than the last day of the history, so it is only a check of the unit and never a new day.
/// </summary>
public static class FundPrices
{
    /// <summary>Days that were read from the source after the download stay: the download would only take them back.</summary>
    public static List<PricePoint> WithNewer(IReadOnlyList<PricePoint> downloaded, IReadOnlyList<PricePoint> stored) =>
        [.. downloaded, .. stored.Where(x => downloaded.Count == 0 || x.Day > downloaded[^1].Day).OrderBy(x => x.Day)];

    public static List<PricePoint> Clean(IReadOnlyList<PricePoint> raw, decimal current, bool mixesUnits, bool isSteady, Action<string> report)
    {
        var points = mixesUnits ? PriceCleaner.FixUnits(raw, current, report) : raw;
        var clean = PriceCleaner.DropSpikes(points, isSteady ? PriceCleaner.SteadyLimit : PriceCleaner.MovingLimit, report);
        PriceCleaner.ReportUnexplained(clean, PriceCleaner.MovingLimit, report);
        return clean;
    }
}
