using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Application.Features.Funds.Queries.GetFund;

/// <summary>The returns come from our own prices, so they match the chart; one is missing when the prices do not reach back far enough.</summary>
/// <param name="PriceOn">The day of the price: fund prices can be days old.</param>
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
    decimal? ReturnYtd = null,
    decimal? Return3M = null,
    decimal? Return6M = null,
    decimal? Fee = null,
    bool? IsFavourite = null,
    DateOnly? PriceOn = null);
