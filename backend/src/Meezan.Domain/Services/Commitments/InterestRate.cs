namespace Meezan.Domain.Services.Commitments;

/// <summary>Yearly rates in percent.</summary>
public static class InterestRate
{
    private const int Steps = 90;

    /// <summary>The stated rate, or the one hidden in the cash price and the number of payments. 0 when nothing is known.</summary>
    public static double EffectiveYearly(InstalmentRateInput input)
    {
        if (input.YearlyRate is > 0) return (double)input.YearlyRate;
        if (input.CashPrice is not > 0 || input.PaymentsTotal is not > 0) return 0;
        return InternalYearly((double)input.CashPrice, (double)input.Amount, input.PaymentsTotal.Value) / Math.Max(1, input.EveryMonths);
    }

    /// <summary>The rate that makes the monthly payments worth the amount received.</summary>
    public static double InternalYearly(double received, double payment, double payments)
    {
        if (received <= 0 || payment * payments <= received) return 0;
        double low = 0, high = 1;
        for (var i = 0; i < Steps; i++)
        {
            var middle = (low + high) / 2;
            if (payment * (1 - Math.Pow(1 + middle, -payments)) / middle > received) low = middle;
            else high = middle;
        }

        return high * 1200;
    }
}
