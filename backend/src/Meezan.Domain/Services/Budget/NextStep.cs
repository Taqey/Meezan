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
        if (input.ToCover > 0) return new(StepCode.CoverOverspend, input.ToCover);

        var extrasOver = input.ExtrasSpent - input.ExtrasLimit;
        if (extrasOver > 0) return new(StepCode.SlowExtras, extrasOver, SavingsExpected: input.SavingsExpected, SavingsTarget: input.SavingsTarget);
        if (input.Due is { } due && due.On.DayNumber - input.Today.DayNumber <= SoonDays) return new(StepCode.DueSoon, due.Amount, due.Name, On: due.On);
        if (input.TopDebt is { Rate: > DebtRates.High } debt && input.UsualSurplus > 0 && (input.HasFirstMonth || input.EmergencyTransfer == 0))
        {
            return new(StepCode.PayHighDebt, input.ExtraForDebt > 0 ? input.ExtraForDebt : null, debt.Name, debt.Rate);
        }

        if (input.EmergencyTransfer > 0) return new(StepCode.FillEmergency, input.EmergencyTransfer);
        if (input.UsualSurplus == 0) return new(StepCode.SaveAnything);
        return new(input.PlanDone ? StepCode.OnTrack : StepCode.StartInvesting);
    }
}
