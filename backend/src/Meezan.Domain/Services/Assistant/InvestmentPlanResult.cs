using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Services.Budget;

namespace Meezan.Domain.Services.Assistant;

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
