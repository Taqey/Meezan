namespace Meezan.Application.V1.Contracts.Market;

public sealed record FundDetailDto(
    string Code,
    string Name,
    string Category,
    string Manager,
    string Currency,
    bool IsShariah,
    IReadOnlyList<ChartRange> ChartRanges,
    string? Logo = null,
    decimal? Price = null,
    decimal? ChangePct = null,
    decimal? Return1Y = null,
    decimal? Return3Y = null,
    int? Risk = null,
    decimal? MaxDrawdown = null,
    decimal? Volatility = null,
    decimal? Size = null,
    decimal? Fee = null,
    string? Minimum = null,
    int? StartYear = null,
    bool? IsFavourite = null);
