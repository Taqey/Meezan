namespace Meezan.Application.V1.Contracts.Market;

public sealed record ShariahStandardDto(
    string Key,
    StandardResult Result,
    decimal? MaxIncome = null,
    decimal? MaxDebt = null);
