using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

/// <summary>Payments that stayed with the user, and nothing else: no money is shown before it is recorded.</summary>
public static class PeriodIncome
{
    public static decimal Calculate(PeriodIncomeInput input) =>
        Rounding.Money(input.Payments.Where(p => p.Destination == PaymentDestination.Keep).Sum(p => p.Amount) + input.CarriedOver);
}
