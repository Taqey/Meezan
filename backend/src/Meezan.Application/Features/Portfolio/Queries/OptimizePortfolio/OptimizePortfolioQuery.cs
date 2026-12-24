using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

/// <summary>Splits an amount over the stocks the user picked, in whole shares.</summary>
public sealed record OptimizePortfolioQuery(OptimizeBody Body) : IRequest<ApiResponse<OptimizeDto>>;
