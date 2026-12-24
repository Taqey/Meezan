namespace Meezan.Application.Features.Shariah.Queries.GetStockShariah;

public sealed record ShariahStandardDto(
    string Key,
    StandardResult Result,
    decimal? MaxIncome = null,
    decimal? MaxDebt = null);
