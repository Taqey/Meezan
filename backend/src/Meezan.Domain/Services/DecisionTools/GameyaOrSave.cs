using Meezan.Domain.Common;
using Meezan.Domain.Entities.Money;

namespace Meezan.Domain.Services.DecisionTools;

/// <summary>Assumes the payout is invested at the same return to the last month.</summary>
public static class GameyaOrSave
{
    public static GameyaOrSaveResult Calculate(GameyaOrSaveInput input)
    {
        var rate = input.ReturnPercent / 1200;
        var pot = input.Payment * input.Months;
        var monthsInvested = input.Months - Math.Min(Math.Max(1, input.Turn), input.Months);
        var gameya = pot * Math.Pow(1 + rate, monthsInvested);
        var alone = rate > 0 ? input.Payment * (Math.Pow(1 + rate, input.Months) - 1) / rate : pot;
        return new(pot, Rounding.Money(gameya), Rounding.Money(alone), Rounding.Money(gameya - alone));
    }
}
