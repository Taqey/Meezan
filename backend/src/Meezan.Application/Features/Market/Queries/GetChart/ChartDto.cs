using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Application.Features.Market.Queries.GetChart;

/// <summary>At most 250 points. t is the day, v the price.</summary>
public sealed record ChartDto(
    ChartRange Range,
    decimal ChangePct,
    decimal Low,
    decimal High,
    IReadOnlyList<DateOnly> T,
    IReadOnlyList<decimal> V);
