namespace Meezan.Application.Common.Interfaces.Integrations;

public interface ISimplyWallStClient
{
    Task<List<SimplyWallStGrowthDto>> FetchEgxGrowthStocksAsync(CancellationToken ct = default);
}
