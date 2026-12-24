using Meezan.Domain.Common;
using Meezan.Domain.Entities.Money;

namespace Meezan.Domain.Services.DecisionTools;

public static class DebtPayoff
{
    public static DebtPayoffResult Calculate(DebtPayoffInput input)
    {
        var rate = input.YearlyRate / 1200;
        var monthlyInterest = Rounding.Money(input.Balance * rate);
        var time = PaymentsToClear(input.Balance, rate, input.Payment);
        if (double.IsInfinity(time)) return new(true, monthlyInterest);

        var faster = PaymentsToClear(input.Balance, rate, input.Payment + input.Extra);
        var interest = time * input.Payment - input.Balance;
        var saved = interest - (faster * (input.Payment + input.Extra) - input.Balance);
        return new(false, monthlyInterest, (int)Math.Ceiling(time), Rounding.Money(interest), (int)Math.Ceiling(faster), Rounding.Money(saved));
    }

    /// <summary>Exact number of payments, with a part for the last one. Infinity when the payment does not cover the interest.</summary>
    private static double PaymentsToClear(double balance, double monthlyRate, double payment)
    {
        if (payment <= balance * monthlyRate) return double.PositiveInfinity;
        if (monthlyRate == 0) return balance / payment;
        return -Math.Log(1 - monthlyRate * balance / payment) / Math.Log(1 + monthlyRate);
    }
}
