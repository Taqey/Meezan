using Meezan.Domain.Assistant;

namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record PlanAmountsBody(
    decimal? Monthly = null,
    decimal? LumpSum = null,
    InvestmentWay? Way = null);
