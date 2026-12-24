using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

/// <summary>Payments that stayed with the user. A salaried user's first period uses its share of the salary until real income arrives; nobody else sees money before it is recorded.</summary>
public static class PeriodIncome
{
    public static decimal Calculate(PeriodIncomeInput input)
    {
        var received = input.Payments.Where(p => p.Destination == PaymentDestination.Keep).Sum(p => p.Amount);
        var estimate = input.IsSalaried && input.IsFirst && !input.Payments.Any(IsMainIncome) ? input.UsualIncome * input.Share : 0;
        return Rounding.Money(estimate + received + input.CarriedOver);
    }

    private static bool IsMainIncome(PeriodPayment payment) => payment.Kind is not (PaymentKind.Bonus or PaymentKind.Other);
}
