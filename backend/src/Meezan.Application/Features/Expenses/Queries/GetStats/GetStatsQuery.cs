using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Expenses.Common.Dtos;

namespace Meezan.Application.Features.Expenses.Queries.GetStats;

public sealed record GetStatsQuery(StatsUnit Unit) : IRequest<ApiResponse<StatsDto>>;
