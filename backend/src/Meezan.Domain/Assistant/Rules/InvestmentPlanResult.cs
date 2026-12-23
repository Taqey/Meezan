using Meezan.Domain.Money.Rules;

namespace Meezan.Domain.Assistant.Rules;

public sealed record InvestmentPlanResult(
    RiskBand Band,
    int Tolerance,
    int Capacity,
    int Score,
    IReadOnlyList<CapacityReason> CapacityReasons,
    PlanRuleCode RuleCode,
    IReadOnlyList<PlanAllocation> Allocations,
    decimal SuggestedMonthly,
    decimal Monthly,
    bool CanPickStocks,
    double StocksPercent,
    double NominalReturn,
    double RealReturn,
    NextStepResult? Warning);
