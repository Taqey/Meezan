using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Portfolio.Queries.RankStocks;

/// <summary>Puts the shares the user picked in order, by the models of the simplifier. Never a recommendation.</summary>
public sealed record RankStocksQuery(RankBody Body) : IRequest<ApiResponse<RankDto>>;
