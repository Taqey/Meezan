using Meezan.Domain.Assistant;
using Meezan.Domain.Assistant.Rules;

namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record InvestmentPlanDto(
    RiskBand Band,
    int Tolerance,
    int Capacity,
    int Score,
    IReadOnlyList<CapacityReason> CapacityReasons,
    PlanRuleCode RuleCode,
    IReadOnlyList<AllocationDto> Allocations,
    decimal SuggestedMonthly,
    decimal Monthly,
    decimal LumpSum,
    InvestmentWay Way,
    bool CanPickStocks,
    decimal StocksPercent,
    decimal NominalReturn,
    decimal RealReturn,
    NextStepDto? Warning = null);
