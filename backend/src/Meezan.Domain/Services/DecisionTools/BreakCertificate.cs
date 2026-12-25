using Meezan.Domain.Common;

namespace Meezan.Domain.Services.DecisionTools;

/// <summary>Simple return to the maturity date both ways.</summary>
public static class BreakCertificate
{
    public static BreakCertificateResult Calculate(BreakCertificateInput input)
    {
        var keep = input.Amount * input.Rate * input.MonthsLeft / 1200;
        var broken = input.Refund * (1 + input.NewRate * input.MonthsLeft / 1200) - input.Amount;
        double? needed = input is { Refund: > 0, MonthsLeft: > 0 } ? Rounding.Money(((input.Amount + keep) / input.Refund - 1) * 1200 / input.MonthsLeft) : null;
        return new(Rounding.Money(keep), Rounding.Money(broken), Rounding.Money(broken - keep), Rounding.Money(input.Amount - input.Refund), needed);
    }
}
