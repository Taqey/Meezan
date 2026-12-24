using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Application.Features.Funds.Queries.GetFund;

/// <summary>The return comes from our own prices, so it matches the chart.</summary>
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
    decimal? Fee = null,
    bool? IsFavourite = null,
    DateOnly? PriceOn = null);
