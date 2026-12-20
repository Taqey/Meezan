using MediatR;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Details.Queries.GetFundCompareChart;

public sealed record GetFundCompareChartQuery(int FundId, string Timeframe = "1Y") : IRequest<FundCompareChartDto>;
