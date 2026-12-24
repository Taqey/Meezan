namespace Meezan.Domain.Services.Income;

/// <summary>Where the user's past months start, for comparisons.</summary>
public static class MonthBounds
{
    /// <summary>Oldest first, the running month last. Before the oldest known start, months step back on the same day.</summary>
    public static IReadOnlyList<DateOnly> Starts(DateOnly current, IEnumerable<DateOnly> knownStarts, int count)
    {
        var starts = knownStarts.Where(day => day < current).Append(current).Distinct().Order().TakeLast(count).ToList();
        var oldest = starts[0];
        for (var back = 1; starts.Count < count; back++) starts.Insert(0, oldest.AddMonths(-back));
        return starts;
    }

    /// <summary>One total for each month. Empty months at the beginning are left out; the running month always stays.</summary>
    public static IReadOnlyList<decimal> Totals(IReadOnlyList<DateOnly> starts, IEnumerable<(DateOnly Day, decimal Amount)> spending)
    {
        var totals = new decimal[starts.Count];
        foreach (var (day, amount) in spending)
        {
            var month = IndexOf(starts, day);
            if (month >= 0) totals[month] += amount;
        }

        return [.. totals[..^1].SkipWhile(total => total == 0), totals[^1]];
    }

    /// <summary>The month a day falls in, or -1 before the first one.</summary>
    public static int IndexOf(IReadOnlyList<DateOnly> starts, DateOnly day)
    {
        for (var i = starts.Count - 1; i >= 0; i--)
        {
            if (day >= starts[i]) return i;
        }

        return -1;
    }
}
