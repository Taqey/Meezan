using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Commitments;

public static class EarlyPayment
{
    /// <summary>Interest avoided by paying everything today. An estimate: the lender may add a fee.</summary>
    public static decimal Saving(EarlyPaymentInput input)
    {
        var rate = input.YearlyRate / 100 * Math.Max(1, input.EveryMonths) / 12;
        if (rate <= 0 || input.PaymentsLeft <= 0) return 0;
        var worthToday = (double)input.Amount * (1 - Math.Pow(1 + rate, -input.PaymentsLeft)) / rate;
        return Rounding.Money(input.Amount * input.PaymentsLeft - (decimal)worthToday);
    }
}
