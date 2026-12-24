using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Assistant.Common.Dtos;

namespace Meezan.Application.Features.Assistant.Queries.GetPlan;

public sealed record GetPlanQuery : IRequest<ApiResponse<InvestmentPlanDto>>;
