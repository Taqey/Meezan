using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Budget;

/// <summary>Only the write that crosses a line, or goes further past the extras limit, warns. It never blocks. Without income there are no limits.</summary>
public static class LimitWarning
{
    public static LimitWarningResult? Check(ThreeLimitsInput before, ThreeLimitsInput after)
    {
        if (after.Income == 0) return null;
        var (old, now) = (ThreeLimits.Calculate(before), ThreeLimits.Calculate(after));

        var extrasOver = OverExtras(now);
        if (extrasOver > Math.Max(0, OverExtras(old))) return new(LimitWarningCode.ExtrasOverLimit, extrasOver, now.SavingsExpected, now.SavingsTarget);

        var essentialsOver = OverEssentials(now);
        return essentialsOver > 0 && OverEssentials(old) <= 0
            ? new(LimitWarningCode.EssentialsOver80, essentialsOver, now.SavingsExpected, now.SavingsTarget)
            : null;
    }

    private static decimal OverExtras(ThreeLimitsResult limits) => limits.ExtrasSpent - limits.ExtrasLimit;

    private static decimal OverEssentials(ThreeLimitsResult limits) => Rounding.Money(limits.EssentialsNeed - limits.Income * (1 - ThreeLimits.SavingsShare));
}
