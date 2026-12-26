using Meezan.Application.Common.Money;
using Meezan.Application.Features.Assistant.Common.Dtos;
using Meezan.Application.Features.Assistant.Common.Models;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Assistant;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Assistant.Common.Helpers;

public static class PlanBuilder
{
    public static InvestmentPlanResult? Build(MoneyPicture picture, PlanFacts facts, AssumptionSet assumptions)
    {
        if (Assessments.Complete(facts.Answers) is not { } answers) return null;
        var money = picture.Facts;
        return InvestmentPlan.Calculate(new(
            answers,
            money.Today.Year - facts.BirthYear,
            StableIncome: money.Income.Any(i => i.Kind == IncomeKind.Salary),
            SoleBreadwinner: money is { Dependants: > 0, HasSecondIncome: false },
            picture.Emergency.Target > 0 ? money.EmergencyFund / picture.Emergency.Target : 1,
            picture.Emergency.Share,
            picture.Usual.Surplus,
            picture.TopDebt?.YearlyRate ?? 0,
            facts.LumpSum,
            assumptions.Returns.ToDictionary(r => r.Key, r => (double)r.Value),
            (double)assumptions.Inflation,
            facts.MonthlyAmount));
    }

    /// <summary>Percentages by bucket, each with its first fund and what the user already bought for it. Never a stock.</summary>
    public static InvestmentPlanDto ToDto(InvestmentPlanResult plan, PlanFacts facts, IReadOnlyList<FundCard> funds)
    {
        var shariahOnly = Assessments.Complete(facts.Answers)!.Universe == InvestmentUniverse.Shariah;
        return new(
            plan.Band,
            plan.Tolerance,
            plan.Capacity,
            plan.Score,
            plan.CapacityReasons,
            plan.RuleCode,
            [.. plan.Allocations.Select(a => new AllocationDto(
                a.Bucket,
                (decimal)a.Percent,
                FundPicks.For(a.Bucket, shariahOnly, funds, plan.Band).FirstOrDefault()?.ToPick(),
                facts.Owned.TryGetValue(a.Bucket, out var owned) ? owned : null))],
            plan.SuggestedMonthly,
            plan.Monthly,
            facts.LumpSum,
            facts.Way,
            plan.CanPickStocks,
            Round(plan.StocksPercent),
            Round(plan.NominalReturn),
            Round(plan.RealReturn),
            plan.Warning?.ToDto());
    }

    private static decimal Round(double value) => decimal.Round((decimal)value, 1, MidpointRounding.AwayFromZero);
}
