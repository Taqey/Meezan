using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Services.Assistant;

public static class EquityRule
{
    private const int MaxEquity = 90;

    /// <summary>The published rule closest to the middle of the score and 100 minus age. The first wins a tie.</summary>
    public static (PlanRuleCode Code, int Equity) Choose(RiskBand band, int score, int age)
    {
        var target = (score + 100 - age) / 2d;
        var (code, equity) = Rules(band, age).MinBy(rule => Math.Abs(rule.Equity - target));
        return (code, Math.Min(MaxEquity, equity));
    }

    private static (PlanRuleCode Code, int Equity)[] Rules(RiskBand band, int age) => band switch
    {
        RiskBand.Conservative => [(PlanRuleCode.HundredMinusAge, 100 - age), (PlanRuleCode.Vanguard40, 40), (PlanRuleCode.Fifty, 50)],
        RiskBand.Balanced => [(PlanRuleCode.HundredTenMinusAge, 110 - age), (PlanRuleCode.Vanguard60, 60)],
        _ => [(PlanRuleCode.HundredTwentyMinusAge, 120 - age), (PlanRuleCode.Vanguard80, 80), (PlanRuleCode.Buffett90, 90)],
    };
}
