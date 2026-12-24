using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Savings;

public static class EmergencyFund
{
    private const int MaxMonths = 12;

    /// <summary>The usual surplus is a fifth of the income, so 20% of the income is all of it.</summary>
    private const decimal FullRate = 20;

    public static EmergencyFundResult Calculate(EmergencyFundInput input)
    {
        var months = Months(input.IncomeKinds, input.Dependants, input.HasSecondIncome);
        // Someone who spends little or nothing on essentials still needs a cushion: never less than one month of income.
        var target = Rounding.Money(Math.Max((input.Essentials + input.MonthlyReserve) * months, input.UsualIncome));
        var need = Rounding.Money(target / months);
        return new(months, need, target, Math.Min(1, EmergencyRate.Of(input.IncomeKinds, input.Saved, target, need).Percent / FullRate));
    }

    /// <summary>Salary beside other income counts as salary; otherwise the least stable kind decides.</summary>
    private static int Months(IReadOnlyCollection<IncomeKind> kinds, int dependants, bool? hasSecondIncome)
    {
        var byIncome = kinds.Count == 0 || kinds.Contains(IncomeKind.Salary) ? 3 : kinds.All(k => k == IncomeKind.Daily) ? 4 : 9;
        if (dependants == 0) return byIncome;
        return Math.Min(MaxMonths, Math.Max(byIncome, 6) + (hasSecondIncome == false ? 3 : 0));
    }
}
