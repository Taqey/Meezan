using Meezan.Domain.Common;

namespace Meezan.Domain.Services.DecisionTools;

public static class FinancialIndependence
{
    public static FinancialIndependenceResult Calculate(FinancialIndependenceInput input)
    {
        var yearly = input.MonthlySpending * 12;
        var target = input.WithdrawalRate > 0 ? yearly / (input.WithdrawalRate / 100) : 0;
        return new(Rounding.Money(yearly), Rounding.Money(target), target > 0 ? Rounding.Money(input.Savings / target * 100) : 0);
    }
}
