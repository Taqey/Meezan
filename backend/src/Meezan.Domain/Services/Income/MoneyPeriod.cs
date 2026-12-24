using Meezan.Domain.Common;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

/// <summary>The user's month runs from one income to the next. A late payment only extends it.</summary>
public static class MoneyPeriod
{
    private const int MinDays = 16;

    public static ResolvedPeriod Resolve(PeriodInput input)
    {
        if (input.LastStart is { } last)
        {
            var end = last.Kind == PaymentKind.Salary && input.SalaryFromDay is { } payday ? NextPayday(last.On, payday) : last.On.AddMonths(1);
            return Build(input.Today, last.On, end, PeriodStart.Payment, isFirst: false, share: 1);
        }

        if (input.IncomeKinds.Count > 0 && input.IncomeKinds.All(kind => kind == IncomeKind.Daily)) return CalendarMonth(input);
        if (input.IncomeKinds.Contains(IncomeKind.Salary) && input.SalaryFromDay is { } fromDay) return FirstSalaryPeriod(input, fromDay);
        return Build(input.Today, input.SetupDay, input.SetupDay.AddMonths(1), PeriodStart.Calendar, isFirst: true, share: 1);
    }

    private static ResolvedPeriod CalendarMonth(PeriodInput input)
    {
        var start = Calendar.FirstOfMonth(input.Today);
        var end = start.AddMonths(1);
        var isFirst = Calendar.MonthsBetween(input.SetupDay, input.Today) == 0;
        return Build(input.Today, start, end, PeriodStart.Calendar, isFirst, isFirst ? ShareFrom(input.SetupDay, start, end) : 1);
    }

    private static ResolvedPeriod FirstSalaryPeriod(PeriodInput input, int fromDay)
    {
        var start = input.SalaryArrived switch
        {
            true => input.SetupDay,
            false => Calendar.LatestDayOfMonth(input.SetupDay.AddDays(-MinDays), fromDay),
            null => Calendar.LatestDayOfMonth(input.SetupDay, fromDay),
        };
        var end = NextPayday(start, fromDay);
        return Build(input.Today, start, end, PeriodStart.Calendar, isFirst: true, ShareFrom(input.SetupDay, start, end));
    }

    /// <summary>A salary that came a few days early must not end its own month.</summary>
    private static DateOnly NextPayday(DateOnly start, int fromDay) => Calendar.NextDayOfMonth(start.AddDays(MinDays), fromDay);

    private static decimal ShareFrom(DateOnly setupDay, DateOnly start, DateOnly end)
    {
        var from = setupDay > start ? setupDay : start;
        return (decimal)Math.Max(0, end.DayNumber - from.DayNumber) / (end.DayNumber - start.DayNumber);
    }

    private static ResolvedPeriod Build(DateOnly today, DateOnly start, DateOnly end, PeriodStart startedBy, bool isFirst, decimal share)
    {
        var left = end.DayNumber - today.DayNumber;
        return new(start, end, Math.Max(0, left), startedBy, isFirst, left <= 0, share);
    }
}
