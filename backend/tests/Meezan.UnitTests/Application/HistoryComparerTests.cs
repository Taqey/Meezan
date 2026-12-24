using Meezan.Application.Common.Events;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.UnitTests.Application;

public sealed class HistoryComparerTests
{
    private static readonly DateOnly Start = new(2026, 10, 1);
    private static readonly DateTime Now = new(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Equal_histories_only_give_the_missing_days()
    {
        var theirs = Prices(40, _ => 1);

        var result = HistoryComparer.Compare([.. theirs.Where((_, i) => i is not 10 and not 39)], theirs);

        Assert.Equal(HistoryVerdict.Same, result.Verdict);
        Assert.Equal([theirs[10], theirs[39]], result.Missing);
        Assert.Empty(result.Steps);
    }

    /// <summary>One free share for ten: the source lowers all old days, ours keep the price of the time and show a fall.</summary>
    [Fact]
    public void One_ratio_before_a_day_is_a_bonus_issue_on_that_day()
    {
        var ours = Prices(40, i => i < 25 ? 1.1m : 1);

        var result = HistoryComparer.Compare(ours, Prices(40, _ => 1));

        Assert.Equal(HistoryVerdict.Stepped, result.Verdict);
        Assert.Equal([new(ours[25].Day, 0.9091m, false)], result.Steps);
    }

    [Fact]
    public void When_every_day_we_hold_moved_the_event_is_on_the_next_day()
    {
        var theirs = Prices(40, _ => 1);

        var result = HistoryComparer.Compare(Prices(39, _ => 2), theirs);

        Assert.Equal(HistoryVerdict.Stepped, result.Verdict);
        Assert.Equal([new(theirs[39].Day, 0.5m, false)], result.Steps);
        Assert.Equal([theirs[39]], result.OtherLevel);
    }

    /// <summary>The days we miss are corrected up to the event and as traded after it, which tells the day.</summary>
    [Fact]
    public void After_a_gap_the_event_is_on_the_first_day_with_a_price_as_traded()
    {
        var theirs = Prices(40, i => i < 35 ? 0.8449123m : 1);

        Assert.Equal([new(theirs[35].Day, 0.8449m, false)], HistoryComparer.Compare(Prices(30, _ => 1), theirs).Steps);
    }

    [Fact]
    public void One_new_day_at_the_new_level_is_enough_at_the_end() =>
        Assert.Equal(0.8m, Assert.Single(HistoryComparer.Compare(Prices(40, i => i < 39 ? 1.25m : 1), Prices(40, _ => 1)).Steps).Ratio);

    [Fact]
    public void Two_issues_are_two_steps() =>
        Assert.Equal([0.8m, 0.5m], HistoryComparer.Compare(Prices(60, i => i < 20 ? 2.5m : i < 40 ? 2 : 1), Prices(60, _ => 1)).Steps.Select(x => x.Ratio));

    [Fact]
    public void A_price_of_ours_that_stood_still_is_not_a_difference()
    {
        var theirs = Prices(60, _ => 1);
        var ours = theirs.Select((x, i) => i is > 20 and < 30 ? x with { Price = theirs[20].Price } : x).ToList();

        Assert.Equal(HistoryVerdict.Same, HistoryComparer.Compare(ours, theirs).Verdict);
    }

    [Fact]
    public void Scattered_differences_have_no_pattern_and_replace_nothing()
    {
        var ours = Prices(60, i => i % 5 == 0 ? 1.04m : 1);

        var result = HistoryComparer.Compare(ours, Prices(60, _ => 1));

        Assert.Equal(HistoryVerdict.NoPattern, result.Verdict);
        Assert.Equal(12, result.Different.Count);
        Assert.Empty(Changes(result, Prices(60, _ => 1)));
    }

    /// <summary>The source did not correct a split that ours has: taking it would draw the fall.</summary>
    [Fact]
    public void A_source_with_its_own_break_is_never_used()
    {
        var theirs = Prices(60, i => i < 30 ? 2 : 1);

        var result = HistoryComparer.Compare(Prices(60, _ => 1), theirs);

        Assert.Equal(HistoryVerdict.SourceBroken, result.Verdict);
        Assert.Equal([theirs[30].Day], result.Breaks);
        Assert.DoesNotContain(Changes(result, theirs, overwrite: true), x => x is PricesReplaced);
    }

    [Fact]
    public void A_source_that_starts_long_after_ours_does_not_replace_it() =>
        Assert.Equal(HistoryVerdict.SourceBroken, HistoryComparer.Compare(Prices(60, i => i < 50 ? 1.25m : 1), Prices(60, _ => 1)[30..]).Verdict);

    [Fact]
    public void A_corrected_history_is_replaced_whole_and_the_event_is_kept()
    {
        var theirs = Prices(40, _ => 1);

        var changes = Changes(HistoryComparer.Compare(Prices(40, i => i < 25 ? 1.25m : 1), theirs), theirs);

        Assert.Equal(theirs, changes.OfType<PricesReplaced>().Single().Points);
        Assert.Equal(new StockEvent("AAA", StockEventKind.Split, theirs[25].Day, Ratio: 0.8m), Assert.Single(changes.OfType<StockEventsRecorded>().Single().Events));
        Assert.DoesNotContain(changes, x => x is PricesRecorded);
    }

    /// <summary>MPRC on 7 December 2026: 32.58, 27.79, 32.76.</summary>
    [Fact]
    public void A_day_the_source_lowered_twice_is_left_out()
    {
        List<PricePoint> theirs = [new(Start, 32.8692m), new(Start.AddDays(1), 32.582648m), new(Start.AddDays(2), 27.787399m), new(Start.AddDays(3), 32.759636m), new(Start.AddDays(4), 32.24m)];
        var notes = new List<string>();

        var kept = StockHistory.DropLoweredTwice(theirs, [new(Start.AddDays(4), 0.8426m, false)], notes.Add);

        Assert.Equal([theirs[0], theirs[1], theirs[3], theirs[4]], kept);
        Assert.Contains("lowered it twice", Assert.Single(notes));
    }

    private static IReadOnlyList<OutboxEvent> Changes(StockGapsResult result, IReadOnlyList<PricePoint> theirs, bool overwrite = false) =>
        StockHistoryChange.For("AAA", theirs, result, overwrite, Now, _ => { });

    /// <summary>A price that moves a little every day, times what the test says.</summary>
    private static List<PricePoint> Prices(int count, Func<int, decimal> times) =>
        [.. Enumerable.Range(0, count).Select(i => new PricePoint(Start.AddDays(i), (100 + (i * 7 % 5)) * times(i)))];
}
