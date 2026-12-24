using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Commitments;

/// <summary>
/// What is due this month: overdue first, then cards and costly debts, then by date.
/// A done one keeps the place it had, because the order uses the due date it covered.
/// </summary>
public static class MonthTasks
{
    public static IReadOnlyList<MonthTask> Of(MonthTasksInput input) =>
        [.. input.Items.Select(item => (Task: TaskOf(item, input.Today, input.MonthEnd), Item: item)).Where(x => x.Task is not null)
            .OrderBy(x => Rank(x.Task!, x.Item)).ThenBy(x => x.Task!.DueOn).ThenBy(x => x.Item.Id).Select(x => x.Task!)];

    private static MonthTask? TaskOf(MonthTaskInput item, DateOnly today, DateOnly monthEnd)
    {
        var dueOn = item.Paid?.DueOn ?? item.NextDue;
        var isDueNow = dueOn < monthEnd;
        var waits = !item.IsFinished && (item.MonthlyReserve > 0 || (isDueNow && item.ReservedSoFar > 0));
        if (item.Paid is null && !waits && !item.IsSetAside) return null;

        var kind = item.Paid is null && !isDueNow && item.EveryMonths != 1 && item.Type != CommitmentType.CreditCard ? MonthTaskKind.SetAside : MonthTaskKind.Pay;
        var whole = item.Paid?.Amount ?? item.Amount;
        var day = item.Paid?.On ?? today;
        return new(
            item.Id,
            kind,
            item.Type,
            item.Name,
            item.MonthlyReserve,
            dueOn,
            item.DueDayKnown,
            kind == MonthTaskKind.Pay && (item.DueDayKnown ? dueOn < day : Calendar.MonthsBetween(dueOn, day) > 0),
            item.Paid is not null || (kind == MonthTaskKind.SetAside && item.IsSetAside),
            whole == item.MonthlyReserve ? null : whole,
            item.YearlyRate > 0 ? item.YearlyRate : null);
    }

    private static int Rank(MonthTask task, MonthTaskInput item) =>
        task.IsOverdue ? 0 : item.Type == CommitmentType.CreditCard || item.YearlyRate > DebtRates.High ? 1 : 2;
}
