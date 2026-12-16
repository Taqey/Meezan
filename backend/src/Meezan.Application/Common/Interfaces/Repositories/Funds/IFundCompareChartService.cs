using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Common.Interfaces.Repositories.Funds;

public interface IFundCompareChartService
{
    Task<FundCompareChartDto> GetFundCompareChartAsync(int fundId, string timeframe = "1Y", CancellationToken cancellationToken = default);
}
