using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Budget;

/// <summary>The 50/30/20 guard: saving at least 20%, extras at most 30%, essentials take what they need up to 80%.</summary>
public static class ThreeLimits
{
    public const decimal ExtrasShare = 0.3m;
    public const decimal SavingsShare = 0.2m;

    public static ThreeLimitsResult Calculate(ThreeLimitsInput input)
    {
        var need = Rounding.Money(Math.Max(input.PlannedEssentials * input.Share, input.EssentialsSpent) + input.MonthlyReserve * input.Share);
        var limit = ExtrasLimit(input.Income, need);
        var expected = Rounding.Money(Math.Max(0, input.Income - need - Math.Max(input.ExtrasSpent, limit)));
        return new(input.Income, need, input.EssentialsSpent, input.ExtrasSpent, limit, expected, Rounding.Money(input.Income * SavingsShare));
    }

    /// <summary>Never what is needed to keep 20% saved.</summary>
    public static decimal ExtrasLimit(decimal income, decimal essentialsNeed) =>
        Rounding.Money(Math.Max(0, Math.Min(income * ExtrasShare, income * (1 - SavingsShare) - essentialsNeed)));
}
