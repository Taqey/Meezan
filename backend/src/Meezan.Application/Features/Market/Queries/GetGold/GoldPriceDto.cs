namespace Meezan.Application.Features.Market.Queries.GetGold;

/// <summary>A gram, without workmanship.</summary>
public sealed record GoldPriceDto(int Karat, decimal Sell, decimal? Buy = null);
