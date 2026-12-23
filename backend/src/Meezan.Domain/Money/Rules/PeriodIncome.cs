namespace Meezan.Domain.Money.Rules;

/// <summary>Payments that stayed with the user. The first period uses its share of the usual income until real income arrives.</summary>
public static class PeriodIncome
{
    public static decimal Calculate(PeriodIncomeInput input)
    {
        var received = input.Payments.Where(p => p.Destination == PaymentDestination.Keep).Sum(p => p.Amount);
        var estimate = input.IsFirst && !input.Payments.Any(IsMainIncome) ? input.UsualIncome * input.Share : 0;
        return Rounding.Money(estimate + received + input.CarriedOver);
    }

    private static bool IsMainIncome(PeriodPayment payment) => payment.Kind is not (PaymentKind.Bonus or PaymentKind.Other);
}
