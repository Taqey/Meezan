using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.Budget;

/// <summary>One thing to do now: the first that applies.</summary>
public static class NextStep
{
    private const int SoonDays = 2;

    public static NextStepResult Choose(NextStepInput input)
    {
        if (!input.SetupDone) return new(StepCode.Setup);
        if (input.Income == 0) return new(StepCode.RecordIncome);
        if (input.UsualSurplus < 0) return new(StepCode.CloseGap, -input.UsualSurplus);
        if (input.InHand < 0) return new(StepCode.CoverOverspend, -input.InHand);

        var extrasOver = input.ExtrasSpent - input.ExtrasLimit;
        if (extrasOver > 0) return new(StepCode.SlowExtras, extrasOver, SavingsExpected: input.SavingsExpected, SavingsTarget: input.SavingsTarget);
        if (input.Due is { } due && due.On.DayNumber - input.Today.DayNumber <= SoonDays) return new(StepCode.DueSoon, due.Amount, due.Name, On: due.On);
        if (input.TopDebt is { Rate: > DebtRates.High } debt && input.EmergencyTransfer < input.UsualSurplus) return new(StepCode.PayHighDebt, Name: debt.Name, Rate: debt.Rate);
        if (input.EmergencyTransfer > 0 && !input.MovedThisPeriod) return new(StepCode.FillEmergency, input.EmergencyTransfer);
        if (input.UsualSurplus == 0) return new(StepCode.SaveAnything);
        return new(input.PlanDone ? StepCode.OnTrack : StepCode.StartInvesting);
    }
}
