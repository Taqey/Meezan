using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Services.Assistant;

/// <summary>What the situation allows, whatever the person feels. The strongest reason is named.</summary>
public static class RiskCapacity
{
    public static (int Capacity, CapacityReason? Reason) Measure(InvestmentPlanInput input)
    {
        if (input.Answers.NeedsMoneySoon) return (33, CapacityReason.NeedSoon);
        if (input.Answers.Horizon < 5) return (66, CapacityReason.Horizon);
        if (!input.StableIncome) return (66, CapacityReason.Income);
        if (input.SoleBreadwinner) return (66, CapacityReason.OnlyIncome);
        if (input.Age >= 55) return (66, CapacityReason.Age);
        return input.EmergencyCoverage < 0.25m ? (66, CapacityReason.Emergency) : (100, null);
    }
}
