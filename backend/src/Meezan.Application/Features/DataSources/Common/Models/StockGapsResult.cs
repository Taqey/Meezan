using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="Missing">Days we do not have, at the same level as the prices we hold around them.</param>
/// <param name="OtherLevel">Days we do not have where the source is at another level, so they would draw a false jump.</param>
/// <param name="Steps">Where the ratio between the two changes.</param>
/// <param name="Different">Days that fit no level.</param>
/// <param name="Breaks">Days where the source moves more than a share may move in a day, and ours does not.</param>
public sealed record StockGapsResult(
    HistoryVerdict Verdict,
    IReadOnlyList<PricePoint> Missing,
    IReadOnlyList<PricePoint> OtherLevel,
    IReadOnlyList<PriceStep> Steps,
    IReadOnlyList<PriceDifference> Different,
    IReadOnlyList<DateOnly> Breaks);
