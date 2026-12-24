using Meezan.Domain.Common;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.DecisionTools;

public static class CashOrInstallment
{
    public static CashOrInstallmentResult Calculate(CashOrInstallmentInput input)
    {
        var total = input.Down + input.Payment * input.Months;
        var rate = InterestRate.InternalYearly(input.Price - input.Down, input.Payment, input.Months);
        return new(Rounding.Money(total), Rounding.Money(total - input.Price), Rounding.Money(rate));
    }
}
