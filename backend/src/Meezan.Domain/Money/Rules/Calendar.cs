namespace Meezan.Domain.Money.Rules;

/// <summary>Month arithmetic. Days 29 to 31 fall on the last day of shorter months.</summary>
public static class Calendar
{
    public static int MonthsBetween(DateOnly from, DateOnly to) => (to.Year - from.Year) * 12 + to.Month - from.Month;

    /// <summary>The latest date on this day of the month, not after the limit.</summary>
    public static DateOnly LatestDayOfMonth(DateOnly limit, int dayOfMonth)
    {
        var sameMonth = DayInMonth(limit, dayOfMonth);
        return sameMonth <= limit ? sameMonth : DayInMonth(FirstOfMonth(limit).AddMonths(-1), dayOfMonth);
    }

    /// <summary>The first date on this day of the month, not before the limit.</summary>
    public static DateOnly NextDayOfMonth(DateOnly limit, int dayOfMonth)
    {
        var sameMonth = DayInMonth(limit, dayOfMonth);
        return sameMonth >= limit ? sameMonth : DayInMonth(FirstOfMonth(limit).AddMonths(1), dayOfMonth);
    }

    public static DateOnly FirstOfMonth(DateOnly day) => new(day.Year, day.Month, 1);

    private static DateOnly DayInMonth(DateOnly month, int dayOfMonth) =>
        new(month.Year, month.Month, Math.Min(dayOfMonth, DateTime.DaysInMonth(month.Year, month.Month)));
}
