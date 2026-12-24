using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Budget;

public static class UsualMonth
{
    public static UsualMonthResult Calculate(UsualMonthInput input)
    {
        var need = input.Essentials + input.MonthlyReserve;
        var limit = ThreeLimits.ExtrasLimit(input.UsualIncome, need);
        var surplus = Rounding.Money(input.UsualIncome - need - limit);
        return new(limit, surplus, Math.Max(0, -surplus));
    }
}
