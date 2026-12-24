using Meezan.Domain.Enums.Stocks;

namespace Meezan.Domain.Services.Stocks;

public static class PriceChart
{
    public const int MaxPoints = 250;

    /// <summary>A history that starts a little late still covers a long range.</summary>
    private const int LongSlack = 26;

    /// <summary>The first day a range needs, counted from the last price.</summary>
    public static DateOnly From(ChartSpan span, DateOnly last) => span switch
    {
        ChartSpan.Day => last.AddDays(-14),
        ChartSpan.Week => last.AddDays(-7),
        ChartSpan.Month => last.AddDays(-30),
        ChartSpan.SixMonths => last.AddDays(-182),
        ChartSpan.ThisYear => new(last.Year, 1, 1),
        ChartSpan.Year => last.AddDays(-365),
        ChartSpan.ThreeYears => last.AddDays(-1095),
        _ => last.AddDays(-1826),
    };

    /// <summary>The ranges the history reaches back to and holds two prices in. Every range ends at the last price, so the one before it decides.</summary>
    public static IReadOnlyList<ChartSpan> Offered(DateOnly first, DateOnly previous, DateOnly last) =>
        first >= last ? [] : [.. Enum.GetValues<ChartSpan>().Where(span => span == ChartSpan.Day || (first <= From(span, last).AddDays(Slack(span)) && previous >= From(span, last)))];

    /// <summary>Null with fewer than two prices in the range.</summary>
    public static PriceChartResult? Build(ChartSpan span, IReadOnlyList<DateOnly> days, IReadOnlyList<decimal> values)
    {
        if (days.Count < 2) return null;
        var from = From(span, days[^1]);
        var start = span == ChartSpan.Day ? days.Count - 2 : FirstAt(days, from);
        var count = days.Count - start;
        if (count < 2) return null;

        var (low, high) = (start, start);
        for (var i = start; i < days.Count; i++)
        {
            if (values[i] < values[low]) low = i;
            if (values[i] > values[high]) high = i;
        }

        var kept = Thin(start, count, low, high);
        var change = decimal.Round((values[^1] / values[start] - 1) * 100, 1, MidpointRounding.AwayFromZero);
        return new([.. kept.Select(i => days[i])], [.. kept.Select(i => values[i])], change, values[low], values[high]);
    }

    private static int FirstAt(IReadOnlyList<DateOnly> days, DateOnly from)
    {
        for (var i = 0; i < days.Count; i++)
        {
            if (days[i] >= from) return i;
        }

        return days.Count;
    }

    /// <summary>Evenly spaced points with both ends, and always the lowest and the highest.</summary>
    private static SortedSet<int> Thin(int start, int count, int low, int high)
    {
        if (count <= MaxPoints) return [.. Enumerable.Range(start, count)];
        const int even = MaxPoints - 2;
        return [.. Enumerable.Range(0, even).Select(i => start + (int)((long)i * (count - 1) / (even - 1))), low, high];
    }

    private static int Slack(ChartSpan span) => span is ChartSpan.Week or ChartSpan.Month ? 1 : LongSlack;
}
