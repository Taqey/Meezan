using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.Assistant;

/// <summary>Budget, emergency fund, debts, investing: always in this order.</summary>
public static class AssistantPath
{
    public static IReadOnlyList<PathItem> Build(AssistantPathInput input) => [Budget(input), Emergency(input), Debts(input), Invest(input)];

    private static PathItem Budget(AssistantPathInput input) => input.SetupDone
        ? new(PathCode.Budget, input.UsualSurplus < 0 ? PathState.Problem : PathState.Done, Math.Abs(input.UsualSurplus))
        : new(PathCode.Budget, PathState.Current);

    private static PathItem Emergency(AssistantPathInput input)
    {
        if (!input.SetupDone) return new(PathCode.Emergency, PathState.Waiting);
        var isMonthDone = input.Saved < input.Target && input.EmergencyDone;
        var state = input.Saved >= input.Target || isMonthDone ? PathState.Done : input.UsualSurplus < 0 ? PathState.Waiting : PathState.Current;
        return new(PathCode.Emergency, state, Math.Min(input.Saved, input.Target), input.Target, IsMonthDone: isMonthDone ? true : null);
    }

    private static PathItem Debts(AssistantPathInput input)
    {
        if (!input.SetupDone) return new(PathCode.Debts, PathState.Waiting);
        return input.Commitments == 0
            ? new(PathCode.Debts, PathState.Done)
            : new(PathCode.Debts, input.CommitmentsDone ? PathState.Done : PathState.Waiting, input.MonthlyReserve, HasHighDebt: input.TopDebtRate > DebtRates.High, IsMonthDone: input.CommitmentsDone ? true : null);
    }

    private static PathItem Invest(AssistantPathInput input) =>
        new(PathCode.Invest, input.Answered >= input.TotalQuestions ? PathState.Done : PathState.Waiting, Band: input.Band, Started: input.Answered > 0);
}
