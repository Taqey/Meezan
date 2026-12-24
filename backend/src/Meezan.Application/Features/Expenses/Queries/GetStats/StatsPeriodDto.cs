namespace Meezan.Application.Features.Expenses.Queries.GetStats;

public sealed record StatsPeriodDto(
    string Key,
    DateOnly Start,
    decimal Total);
