using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.DecisionTools;

/// <summary>2.5% of what reaches the price of 85 grams of 21k gold and stays a lunar year.</summary>
public static class Zakat
{
    private const int NisabGrams = 85;
    private const decimal Rate = 0.025m;

    public static ZakatResult Calculate(ZakatInput input)
    {
        if (input.Gold21Price <= 0) return new(0, 0, false, 0);
        var nisab = Rounding.Money(input.Gold21Price * NisabGrams);
        var deducted = input.Deduct switch { DebtDeduction.Year => input.DebtThisYear, DebtDeduction.All => input.DebtAll, _ => 0 };
        var counted = Math.Max(0, input.Savings - deducted);
        var isDue = counted >= nisab;
        var showOther = input.Savings >= nisab;

        return new(
            nisab,
            deducted,
            isDue,
            Due(counted, nisab),
            isDue ? null : nisab - counted,
            showOther && deducted > 0 ? Due(input.Savings, nisab) : null,
            showOther && deducted == 0 && input.DebtAll > 0 ? Due(Math.Max(0, input.Savings - input.DebtAll), nisab) : null);
    }

    private static decimal Due(decimal counted, decimal nisab) => counted >= nisab ? Rounding.Money(counted * Rate) : 0;
}
