using Meezan.Application.Common.Events;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>What a fetched history does to the stored one. A series never holds two price levels: it is either added to or replaced whole.</summary>
public static class StockHistoryChange
{
    /// <summary>A smaller step is replaced like the others, but it is too small to be called an event.</summary>
    private const decimal SmallestEvent = 0.97m;

    private const int MostDaysInNote = 8;

    /// <param name="overwrite">An admin decided for a share that has no pattern. A broken source is never used.</param>
    public static IReadOnlyList<OutboxEvent> For(string ticker, IReadOnlyList<PricePoint> points, StockGapsResult result, bool overwrite, DateTime now, Action<string> note)
    {
        if (result.Verdict == HistoryVerdict.Stepped || (overwrite && result.Verdict != HistoryVerdict.SourceBroken))
        {
            note($"{ticker}: the whole history was replaced{string.Concat(result.Steps.Select(x => $", {x.Ratio} on {(x.IsApproximate ? "about " : "")}{x.Day:yyyy-MM-dd}"))}. Worked out from prices.");
            List<OutboxEvent> events = [new PricesReplaced(PriceSeriesKind.Stock, ticker, StockHistory.DropLoweredTwice(points, result.Steps, text => note($"{ticker}: {text}")))];
            var splits = result.Verdict == HistoryVerdict.Stepped
                ? result.Steps.Where(x => x.Ratio <= SmallestEvent).Select(x => new StockEvent(ticker, StockEventKind.Split, x.Day, Ratio: x.Ratio, IsApproximate: x.IsApproximate)).ToList()
                : [];
            if (splits.Count > 0) events.Add(new StockEventsRecorded(splits, [], now));
            return events;
        }

        if (result.Verdict == HistoryVerdict.NoPattern) note($"{ticker}: {result.Different.Count} days differ without a pattern, nothing was replaced. The largest: {Largest(result.Different)}.");
        if (result.Verdict == HistoryVerdict.SourceBroken) note($"{ticker}: prices differ, but the source starts late or is not corrected itself{string.Concat(result.Breaks.Take(MostDaysInNote).Select(x => $", {x:yyyy-MM-dd}"))}. Nothing was replaced.");
        if (result.OtherLevel.Count > 0) note($"{ticker}: {result.OtherLevel.Count} missing days left out, the source is at another level there.");
        return result.Missing.Count > 0 ? [new PricesRecorded(PriceSeriesKind.Stock, ticker, result.Missing)] : [];
    }

    private static string Largest(IReadOnlyList<PriceDifference> days) =>
        string.Join(", ", days.OrderByDescending(x => Math.Abs(x.Ratio - 1)).Take(MostDaysInNote).Select(x => $"{x.Day:yyyy-MM-dd} {(x.Ratio - 1) * 100:+0.#;-0.#}%"));
}
