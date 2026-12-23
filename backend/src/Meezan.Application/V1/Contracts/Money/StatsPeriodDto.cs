namespace Meezan.Application.V1.Contracts.Money;

public sealed record StatsPeriodDto(
    string Key,
    DateOnly Start,
    decimal Total);
