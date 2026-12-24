using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Savings;

public static class EmergencyFund
{
    private const int MaxMonths = 12;

    public static EmergencyFundResult Calculate(EmergencyFundInput input)
    {
        var surplus = Math.Max(0, input.Surplus);
        var months = Months(input.IncomeKinds, input.Dependants, input.HasSecondIncome);
        var need = Rounding.Money(input.Essentials + input.MonthlyReserve);
        var target = need * months;
        var share = Share(input.Saved, target, need);
        var missing = Math.Max(0, target - input.Saved);
        var transfer = Rounding.Money(Math.Min(Rounding.To50(surplus * share), Math.Min(surplus, missing)));
        return new(months, need, target, share, transfer, transfer > 0 ? (int)Math.Ceiling(missing / transfer) : null);
    }

    /// <summary>Only what can be used within days: cash, currency and money market funds.</summary>
    public static decimal Saved(IEnumerable<SavedAmount> savings) =>
        savings.Where(s => s.Kind is SavingsKind.Cash or SavingsKind.Currency || (s.Kind == SavingsKind.Funds && s.IsMoneyMarket)).Sum(s => s.Amount);

    /// <summary>Salary beside other income counts as salary; otherwise the least stable kind decides.</summary>
    private static int Months(IReadOnlyCollection<IncomeKind> kinds, int dependants, bool? hasSecondIncome)
    {
        var byIncome = kinds.Count == 0 || kinds.Contains(IncomeKind.Salary) ? 3 : kinds.All(k => k == IncomeKind.Daily) ? 4 : 9;
        if (dependants == 0) return byIncome;
        return Math.Min(MaxMonths, Math.Max(byIncome, 6) + (hasSecondIncome == false ? 3 : 0));
    }

    private static decimal Share(decimal saved, decimal target, decimal monthlyNeed)
    {
        if (saved >= target) return 0;
        if (saved < monthlyNeed) return 1;
        if (saved * 3 < target) return 0.75m;
        return saved * 3 < target * 2 ? 0.5m : 0.25m;
    }
}
