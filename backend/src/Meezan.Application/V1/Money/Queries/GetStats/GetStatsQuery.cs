using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Queries.GetStats;

public sealed record GetStatsQuery(StatsUnit Unit) : IRequest<ApiResponse<StatsDto>>;
