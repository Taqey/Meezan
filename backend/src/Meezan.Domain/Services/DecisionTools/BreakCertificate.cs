using Meezan.Domain.Common;

namespace Meezan.Domain.Services.DecisionTools;

/// <summary>Simple return to the maturity date both ways.</summary>
public static class BreakCertificate
{
    public static BreakCertificateResult Calculate(BreakCertificateInput input)
    {
        var keep = input.Amount * input.Rate * input.MonthsLeft / 1200;
        var broken = input.Amount * (1 - input.PenaltyPercent / 100) * (1 + input.NewRate * input.MonthsLeft / 1200) - input.Amount;
        return new(Rounding.Money(keep), Rounding.Money(broken), Rounding.Money(broken - keep));
    }
}
