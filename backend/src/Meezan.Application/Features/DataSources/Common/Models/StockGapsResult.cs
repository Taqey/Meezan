using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="Missing">Days we do not have, at the same level as the prices we hold around them.</param>
/// <param name="Different">Days we hold with another price.</param>
/// <param name="OtherLevel">Days we do not have, but the source is at another level there (a split or bonus issue ours misses), so they would draw a false jump.</param>
public sealed record StockGapsResult(IReadOnlyList<PricePoint> Missing, IReadOnlyList<PricePoint> Different, IReadOnlyList<PricePoint> OtherLevel);
