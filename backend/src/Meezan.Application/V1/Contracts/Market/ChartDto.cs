namespace Meezan.Application.V1.Contracts.Market;

/// <summary>At most 250 points. t is the day, v the price.</summary>
public sealed record ChartDto(
    ChartRange Range,
    decimal ChangePct,
    decimal Low,
    decimal High,
    IReadOnlyList<DateOnly> T,
    IReadOnlyList<decimal> V);
