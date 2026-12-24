using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Application.Features.Watchlist.Common.Dtos;

namespace Meezan.Application.Features.Market.Queries.GetChart;

public sealed record GetChartQuery(FavouriteKind Kind, string Code, ChartRange Range) : IRequest<ApiResponse<ChartDto>>;
