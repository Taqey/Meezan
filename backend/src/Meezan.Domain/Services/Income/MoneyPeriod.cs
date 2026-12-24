using Meezan.Domain.Common;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

/// <summary>The user's month runs from one income to the next, whenever it comes. No payday is asked for or guessed.</summary>
public static class MoneyPeriod
{
    public static ResolvedPeriod Resolve(PeriodInput input)
    {
        if (input.LastStart is { } last) return Build(input.Today, last.On, last.On.AddMonths(1), PeriodStart.Payment, isFirst: false);
        if (input.IncomeKinds.Count == 0 || input.IncomeKinds.Any(kind => kind != IncomeKind.Daily)) return Build(input.Today, input.SetupDay, input.SetupDay.AddMonths(1), PeriodStart.Calendar, isFirst: true);

        var start = Calendar.FirstOfMonth(input.Today);
        return Build(input.Today, start, start.AddMonths(1), PeriodStart.Calendar, Calendar.MonthsBetween(input.SetupDay, input.Today) == 0);
    }

    private static ResolvedPeriod Build(DateOnly today, DateOnly start, DateOnly end, PeriodStart startedBy, bool isFirst) =>
        new(start, end, Math.Max(0, end.DayNumber - today.DayNumber), startedBy, isFirst);
}
