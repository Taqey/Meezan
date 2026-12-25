using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Application.Features.Market.Queries.GetGold;

/// <summary>21 karat is what the source says; the others follow from it.</summary>
/// <param name="On">The day of the price.</param>
/// <param name="ChangePct">Against the last price before that day, the one of <paramref name="ChangeFrom"/>.</param>
/// <param name="PastUntil">Days up to this one came once from <paramref name="PastSource"/>.</param>
public sealed record GoldDto(
    string Source,
    DateOnly On,
    IReadOnlyList<GoldPriceDto> Karats,
    decimal PoundSell,
    IReadOnlyList<ChartRange> ChartRanges,
    DateTime? At = null,
    decimal? PoundBuy = null,
    decimal? ChangePct = null,
    DateOnly? ChangeFrom = null,
    DateOnly? HistoryFrom = null,
    DateOnly? PastUntil = null,
    string? PastSource = null);
