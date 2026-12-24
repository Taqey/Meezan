using Meezan.Domain.Services.Income;

namespace Meezan.Domain.Services.Expenses;

/// <summary>Spending by period, oldest first. The last period is still running.</summary>
public static class SpendingStats
{
    public static SpendingStatsResult Build(IReadOnlyList<DateOnly> starts, IReadOnlyCollection<(DateOnly Day, decimal Amount)> spending, DateOnly today, int atLeast = 1)
    {
        var totals = MonthBounds.Totals(starts, spending);
        if (totals.Count < atLeast) totals = [.. Enumerable.Repeat(0m, Math.Min(atLeast, starts.Count) - totals.Count), .. totals];
        var shown = starts.TakeLast(totals.Count).ToList();
        var average = StatsAverage.Calculate(totals.Select((total, i) => new PeriodTotal(total, IsComplete: i < totals.Count - 1)));
        return new([.. shown.Zip(totals)], average, SameDaysBefore(starts, spending, today));
    }

    public static IReadOnlyList<DateOnly> DayStarts(DateOnly today, int count) => [.. Enumerable.Range(1, count).Select(i => today.AddDays(i - count))];

    /// <summary>The Egyptian week: Saturday to Friday.</summary>
    public static IReadOnlyList<DateOnly> WeekStarts(DateOnly today, int count)
    {
        var current = today.AddDays(-(((int)today.DayOfWeek + 1) % 7));
        return [.. Enumerable.Range(1, count).Select(i => current.AddDays(7 * (i - count)))];
    }

    public static IReadOnlyList<DateOnly> YearStarts(DateOnly today, int count) =>
        [.. Enumerable.Range(1, count).Select(i => new DateOnly(today.Year + i - count, 1, 1))];

    private static decimal? SameDaysBefore(IReadOnlyList<DateOnly> starts, IEnumerable<(DateOnly Day, decimal Amount)> spending, DateOnly today)
    {
        if (starts.Count < 2) return null;
        var (before, current) = (starts[^2], starts[^1]);
        var until = before.AddDays(today.DayNumber - current.DayNumber);
        var total = spending.Where(s => s.Day >= before && s.Day <= until && s.Day < current).Sum(s => s.Amount);
        return total > 0 ? total : null;
    }
}
