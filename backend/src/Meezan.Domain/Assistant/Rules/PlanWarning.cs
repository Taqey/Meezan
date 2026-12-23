using Meezan.Domain.Money.Rules;

namespace Meezan.Domain.Assistant.Rules;

/// <summary>What comes before investing. The plan is still shown under it.</summary>
public static class PlanWarning
{
    public static NextStepResult? Check(InvestmentPlanInput input)
    {
        var fillEmergency = new NextStepResult(StepCode.FillEmergency, Rounding.To50(input.UsualSurplus * input.EmergencyShare));
        if (input.UsualSurplus < 0) return new(StepCode.CloseGap, -input.UsualSurplus);
        if (input.UsualSurplus == 0) return new(StepCode.SaveAnything);
        if (input.TopDebtRate > DebtRates.High) return new(StepCode.PayHighDebt, Rate: input.TopDebtRate);
        if (input.EmergencyShare == 1) return fillEmergency;
        if (input.TopDebtRate >= DebtRates.Costly) return new(StepCode.PayHighDebt, Rate: input.TopDebtRate);
        return input.EmergencyShare > 0 ? fillEmergency : null;
    }
}
