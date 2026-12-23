using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Portfolio.Queries.OptimizePortfolio;

/// <summary>Splits an amount over the stocks the user picked, in whole shares.</summary>
public sealed record OptimizePortfolioQuery(OptimizeBody Body) : IRequest<ApiResponse<OptimizeDto>>;
