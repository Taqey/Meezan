using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Details.Queries.GetFundCompareChart;

public sealed class GetFundCompareChartQueryHandler : IRequestHandler<GetFundCompareChartQuery, FundCompareChartDto>
{
    private readonly IFundCompareChartService _compareChart;

    public GetFundCompareChartQueryHandler(IFundCompareChartService compareChart)
    {
        _compareChart = compareChart;
    }

    public Task<FundCompareChartDto> Handle(GetFundCompareChartQuery request, CancellationToken cancellationToken)
        => _compareChart.GetFundCompareChartAsync(request.FundId, request.Timeframe, cancellationToken);
}
