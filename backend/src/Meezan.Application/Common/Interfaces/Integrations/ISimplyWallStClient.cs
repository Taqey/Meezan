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

public interface ISimplyWallStClient
{
    Task<List<SimplyWallStGrowthDto>> FetchEgxGrowthStocksAsync(CancellationToken ct = default);
}
