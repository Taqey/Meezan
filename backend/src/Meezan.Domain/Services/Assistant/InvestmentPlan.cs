using Meezan.Domain.Common;
using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.Assistant;

/// <summary>Willingness from the seven situations, capped by the capacity of the situation, turned into shares by bucket.</summary>
public static class InvestmentPlan
{
    private const int Experienced = 10;

    public static InvestmentPlanResult Calculate(InvestmentPlanInput input)
    {
        var tolerance = input.Answers.Tolerance;
        var (capacity, reason) = RiskCapacity.Measure(input);
        var score = (int)Rounding.HalfUp(Math.Min(tolerance, capacity));
        var band = score <= 33 ? RiskBand.Conservative : score <= 66 ? RiskBand.Balanced : RiskBand.Growth;

        var suggested = SuggestMonthly(input);
        var monthly = input.Monthly ?? suggested;
        var (code, shares) = BucketAllocation.Allocate(input, band, score, Math.Max(monthly, input.UsualSurplus));
        var nominal = shares.Sum(s => s.Percent * input.Returns[s.Bucket] / 100);

        return new(
            band,
            (int)Rounding.HalfUp(tolerance),
            capacity,
            score,
            reason is { } because ? [because] : [],
            code,
            shares,
            suggested,
            monthly,
            CanPickStocks: input.Answers is { Experience: Experienced, FollowUp: FollowUp.Self },
            StocksPercent: shares.Where(s => s.Bucket is AssetClass.Core or AssetClass.Sat).Sum(s => s.Percent),
            nominal,
            RealReturn.Calculate(nominal, input.Inflation),
            PlanWarning.Check(input));
    }

    /// <summary>What is left after the emergency fund's part, then after the debt's part.</summary>
    private static decimal SuggestMonthly(InvestmentPlanInput input)
    {
        var free = Rounding.To50(Math.Max(0, input.UsualSurplus) * (1 - input.EmergencyShare));
        var debtShare = input.TopDebtRate > DebtRates.High ? 1 : input.TopDebtRate >= DebtRates.Costly ? 0.5m : 0;
        return Rounding.To50(free * (1 - debtShare));
    }
}
