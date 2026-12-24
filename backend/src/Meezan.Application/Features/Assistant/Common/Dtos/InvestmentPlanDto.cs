using Meezan.Application.Common.Models;
using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Services.Assistant;

namespace Meezan.Application.Features.Assistant.Common.Dtos;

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
