using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Market.Queries.GetChart;

/// <param name="Amount">Cash for each share, for a dividend.</param>
/// <param name="Ratio">What older prices were multiplied by, for bonus shares or a split.</param>
/// <param name="IsApproximate">The day is worked out from prices and may be a few days off.</param>
public sealed record ChartEventDto(DateOnly T, StockEventKind Kind, decimal? Amount = null, decimal? Ratio = null, bool? IsApproximate = null);
