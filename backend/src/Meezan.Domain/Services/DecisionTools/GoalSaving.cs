using Meezan.Domain.Common;

namespace Meezan.Domain.Services.DecisionTools;

public static class GoalSaving
{
    public static GoalSavingResult Calculate(GoalSavingInput input)
    {
        var future = input.Cost * Math.Pow(1 + input.Inflation / 100, input.Months / 12d);
        return new(Rounding.Money(future), Rounding.Money(Math.Max(0, (future - input.Saved) / Math.Max(1, input.Months))));
    }
}
