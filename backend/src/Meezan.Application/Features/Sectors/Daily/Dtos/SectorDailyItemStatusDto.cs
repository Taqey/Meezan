namespace Meezan.Application.Features.Sectors.Daily.Dtos;

public sealed record SectorDailyItemStatusDto(
    int SectorId,
    DateOnly TradingDate,
    decimal? ChangePct,
    decimal MarketCapTotal,
    decimal Coverage,
    bool Approximate,
    int StocksUsed,
    int StocksTotal,
    int Advancers,
    int Decliners,
    int Unchanged,
    decimal WeightShareRose,
    string Method,
    string TopContributorsJson,
    DateTime ComputedAt);
