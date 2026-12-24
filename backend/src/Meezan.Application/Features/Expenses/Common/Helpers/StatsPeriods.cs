using Meezan.Application.Features.Expenses.Common.Dtos;
using Meezan.Domain.Services.Expenses;
using Meezan.Domain.Services.Income;

namespace Meezan.Application.Features.Expenses.Common.Helpers;

/// <summary>Which periods the statistics show: 14 days, 8 weeks, 12 of the user's months, 5 years.</summary>
public static class StatsPeriods
{
    private const int Days = 14;
    private const int Weeks = 8;
    private const int Months = 12;
    private const int Years = 5;

    /// <summary>The first day needed, before the real month starts are known.</summary>
    public static DateOnly From(StatsUnit unit, DateOnly today, DateOnly monthStart) => unit switch
    {
        StatsUnit.Day => SpendingStats.DayStarts(today, Days)[0],
        StatsUnit.Week => SpendingStats.WeekStarts(today, Weeks)[0],
        StatsUnit.Year => SpendingStats.YearStarts(today, Years)[0],
        _ => monthStart.AddMonths(-Months),
    };

    public static IReadOnlyList<DateOnly> Starts(StatsUnit unit, DateOnly today, DateOnly monthStart, IReadOnlyList<DateOnly> knownMonths) => unit switch
    {
        StatsUnit.Day => SpendingStats.DayStarts(today, Days),
        StatsUnit.Week => SpendingStats.WeekStarts(today, Weeks),
        StatsUnit.Year => SpendingStats.YearStarts(today, Years),
        _ => MonthBounds.Starts(monthStart, knownMonths, Months),
    };

    /// <summary>One day or week of rent would dwarf the others.</summary>
    public static bool LeavesOutRent(StatsUnit unit) => unit is StatsUnit.Day or StatsUnit.Week;

    /// <summary>Days show a full week from the first expense on, so the chart has a shape at once.</summary>
    public static int AtLeast(StatsUnit unit) => unit == StatsUnit.Day ? 7 : 1;

    public static string Key(DateOnly start) => start.ToString("yyyy-MM-dd");
}
