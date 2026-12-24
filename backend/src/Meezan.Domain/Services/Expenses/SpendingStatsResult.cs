namespace Meezan.Domain.Services.Expenses;

/// <param name="CompareWith">The same number of days of the period before; null when nothing was spent in them.</param>
public sealed record SpendingStatsResult(IReadOnlyList<(DateOnly Start, decimal Total)> Periods, decimal Average, decimal? CompareWith);
