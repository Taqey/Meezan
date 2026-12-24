using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Assistant;

/// <summary>Percentages by bucket. Core index funds hold the larger part of the stocks.</summary>
public static class BucketAllocation
{
    private const decimal SmallMonthly = 3000;

    public static (PlanRuleCode Code, IReadOnlyList<PlanAllocation> Shares) Allocate(InvestmentPlanInput plan, RiskBand band, int score, decimal monthlyMoney)
    {
        var (code, shares) = Choose(plan, band, score, monthlyMoney);
        return (code, [.. shares.Where(s => s.Percent > 0).Select(s => s with { Percent = Math.Round(s.Percent, 1, MidpointRounding.AwayFromZero) })]);
    }

    private static (PlanRuleCode Code, PlanAllocation[] Shares) Choose(InvestmentPlanInput plan, RiskBand band, int score, decimal monthlyMoney)
    {
        var shariah = plan.Answers.Universe == InvestmentUniverse.Shariah;
        var gold = plan.Answers.Gold == GoldChoice.Yes ? GoldShare(band) : 0;

        if (plan.Answers.NeedsMoneySoon) return (PlanRuleCode.ShortHorizon, Safe(100 - gold, gold, shariah));
        if (monthlyMoney < SmallMonthly && plan.LumpSum < SmallMonthly * 12) return (PlanRuleCode.SmallAmount, Small(gold > 0));
        if (plan.Age >= 60) return (PlanRuleCode.Age60, shariah ? Older(65, 0, 35, gold) : Older(45, 30, 25, gold));
        if (plan.Age >= 50) return (PlanRuleCode.Age50, shariah ? Older(55, 0, 45, gold) : Older(35, 25, 40, gold));

        var (code, equity) = EquityRule.Choose(band, score, plan.Age);
        return (code, Growing(equity, CoreShare(band), Math.Min(gold, 100 - equity)));
    }

    private static PlanAllocation[] Safe(double rest, double gold, bool shariah) => shariah
        ? [new(AssetClass.Fi, rest), new(AssetClass.Gold, gold)]
        : [new(AssetClass.Fi, rest * 0.65), new(AssetClass.CapitalPreservation, rest * 0.35), new(AssetClass.Gold, gold)];

    private static PlanAllocation[] Small(bool withGold) =>
        [new(AssetClass.Balanced, 60), new(AssetClass.Fi, withGold ? 30 : 40), new(AssetClass.Gold, withGold ? 10 : 0)];

    private static PlanAllocation[] Older(double moneyMarket, double preservation, double balancedAndGold, double gold) =>
        [new(AssetClass.Fi, moneyMarket), new(AssetClass.CapitalPreservation, preservation), new(AssetClass.Balanced, balancedAndGold - gold), new(AssetClass.Gold, gold)];

    private static PlanAllocation[] Growing(double equity, double coreShare, double gold) =>
        [new(AssetClass.Core, equity * coreShare), new(AssetClass.Sat, equity * (1 - coreShare)), new(AssetClass.Fi, 100 - equity - gold), new(AssetClass.Gold, gold)];

    private static double GoldShare(RiskBand band) => band switch { RiskBand.Conservative => 10, RiskBand.Balanced => 7.5, _ => 5 };

    private static double CoreShare(RiskBand band) => band switch { RiskBand.Conservative => 0.8, RiskBand.Balanced => 0.7, _ => 0.6 };
}
