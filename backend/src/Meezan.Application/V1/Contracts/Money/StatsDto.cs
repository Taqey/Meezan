namespace Meezan.Application.V1.Contracts.Money;

/// <summary>compareWith is the same number of days of the previous period while the period is still running.</summary>
public sealed record StatsDto(
    StatsUnit Unit,
    decimal Average,
    IReadOnlyList<StatsPeriodDto> Periods,
    decimal? CompareWith = null);
