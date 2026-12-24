using Meezan.Domain.Common;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.DecisionTools;

/// <summary>A flat rate is charged on the whole amount to the last payment; the true rate counts only what is still owed.</summary>
public static class TrueLoanRate
{
    public static TrueLoanRateResult Calculate(TrueLoanRateInput input)
    {
        var months = input.Years * 12;
        var payment = months > 0 ? input.Amount * (1 + input.FlatRate / 100 * input.Years) / months : 0;
        var fee = input.Amount * input.FeePercent / 100;
        var rate = InterestRate.InternalYearly(input.Amount - fee, payment, months);
        return new(Rounding.Money(rate), Rounding.Money(payment), Rounding.Money(payment * months - input.Amount + fee));
    }
}
