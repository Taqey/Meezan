using Meezan.Domain.Enums.Assistant;

namespace Meezan.Application.Features.Assistant.Commands.UpdatePlan;

public sealed record PlanAmountsBody(
    decimal? Monthly = null,
    decimal? LumpSum = null,
    InvestmentWay? Way = null);
