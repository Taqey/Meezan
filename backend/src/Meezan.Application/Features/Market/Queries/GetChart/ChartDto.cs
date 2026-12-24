using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Application.Features.Market.Queries.GetChart;

/// <summary>At most 250 points. t is the day, v the price.</summary>
/// <param name="Events">What happened to a stock inside the range, oldest first. Not sent when there is nothing.</param>
public sealed record ChartDto(
    ChartRange Range,
    decimal ChangePct,
    decimal Low,
    decimal High,
    IReadOnlyList<DateOnly> T,
    IReadOnlyList<decimal> V,
    IReadOnlyList<ChartEventDto>? Events = null);
