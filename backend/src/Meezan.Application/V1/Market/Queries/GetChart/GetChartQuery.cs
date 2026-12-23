using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetChart;

public sealed record GetChartQuery(FavouriteKind Kind, string Code, ChartRange Range) : IRequest<ApiResponse<ChartDto>>;
