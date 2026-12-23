using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Assistant;

namespace Meezan.Application.V1.Assistant.Queries.GetPlan;

public sealed record GetPlanQuery : IRequest<ApiResponse<InvestmentPlanDto>>;
