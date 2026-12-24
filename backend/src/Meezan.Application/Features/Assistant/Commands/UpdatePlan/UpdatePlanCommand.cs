using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Commands.UpdatePlan;

/// <summary>What is not sent stays as it was.</summary>
public sealed record UpdatePlanCommand(PlanAmountsBody Body) : IRequest<ApiResponse>, IChangesUserData;
