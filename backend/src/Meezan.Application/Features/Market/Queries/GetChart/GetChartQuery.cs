using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Application.Features.Market.Queries.GetChart;

public sealed record GetChartQuery(PriceSeriesKind Kind, string Code, ChartRange Range) : IRequest<ApiResponse<ChartDto>>;
