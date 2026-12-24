using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Domain.Enums.Funds;

namespace Meezan.Application.Features.Funds.Queries.GetFund;

/// <param name="PriceOn">The day of the price: fund prices can be days old.</param>
/// <param name="Return1YSource">history when it is our number, the same as the chart; provider when our prices do not reach back far enough.</param>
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
    bool? IsFavourite = null,
    DateOnly? PriceOn = null,
    ReturnSource? Return1YSource = null,
    ReturnSource? Return3YSource = null);
