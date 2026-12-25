using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Application.Features.Market.Queries.GetChart;

namespace Meezan.Application.Features.Market.Queries.GetGoldChart;

public sealed record GetGoldChartQuery(ChartRange Range) : IRequest<ApiResponse<ChartDto>>;
