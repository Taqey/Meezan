using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.DecisionTools;

/// <summary>This month's extras first, then savings above the emergency fund, then what is left every month.</summary>
public static class CanAfford
{
    private const int MaxMonths = 120;

    public static CanAffordResult Calculate(CanAffordInput input)
    {
        if (input.MonthlyIncome <= 0) return new(CanAffordVerdict.NeedsIncome);
        var ofIncome = input.Price / input.MonthlyIncome;
        return Verdict(input) with { WorkDays = Rounding.Money(ofIncome * 30), IncomePercent = Rounding.Money(ofIncome * 100) };
    }

    private static CanAffordResult Verdict(CanAffordInput input)
    {
        if (input.Price <= input.ExtrasLeft) return new(CanAffordVerdict.FromExtras, LeftAfter: Rounding.Money(input.ExtrasLeft - input.Price));
        if (input.Price <= input.FreeSavings) return new(CanAffordVerdict.FromSavings, LeftAfter: Rounding.Money(input.FreeSavings - input.Price));
        if (input.MonthlySurplus <= 0) return new(CanAffordVerdict.No);
        var months = Math.Ceiling((input.Price - input.ExtrasLeft) / input.MonthlySurplus);
        return months <= MaxMonths ? new(CanAffordVerdict.Later, Months: (int)months) : new(CanAffordVerdict.TooFar);
    }
}
