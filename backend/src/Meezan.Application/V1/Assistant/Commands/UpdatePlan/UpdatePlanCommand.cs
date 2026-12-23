using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Assistant;

namespace Meezan.Application.V1.Assistant.Commands.UpdatePlan;

/// <summary>What is not sent stays as it was.</summary>
public sealed record UpdatePlanCommand(PlanAmountsBody Body) : IRequest<ApiResponse>, IChangesUserData;
