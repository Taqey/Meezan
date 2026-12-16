namespace Meezan.Application.Common.Interfaces.Integrations;

public sealed record SimplyWallStGrowthDto(
    string Ticker,
    string CompanyName,
    decimal? SharePrice,
    decimal? PeRatio,
    decimal? EarningsGrowthPct,
    decimal? RevenueGrowthPct,
    decimal? PegRatio
);
