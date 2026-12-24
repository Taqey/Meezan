using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.UnitTests.Application;

public sealed class StockHistoryTests
{
    private static readonly DateOnly Start = new(2026, 12, 1);

    [Fact]
    public void Today_is_not_a_finished_day() =>
        Assert.Equal(Days(10, 11), StockHistory.Clean(Days(10, 11, 12), Start, Start.AddDays(2), _ => { }));

    [Fact]
    public void Days_before_a_break_in_level_are_left_out_and_said()
    {
        var notes = new List<string>();

        Assert.Equal([Day(2, 50), Day(3, 51), Day(4, 52)], StockHistory.Clean(Days(10, 11, 50, 51, 52), Start, Start.AddDays(9), notes.Add));
        Assert.Contains("2 days before 2026-12-03", Assert.Single(notes));
    }

    [Fact]
    public void A_history_that_jumps_every_day_is_not_believed() =>
        Assert.Contains("steps of more than 30%", StockHistory.Doubt(Days(10, 16, 10, 16, 10, 16), 16, Start.AddDays(5)));

    [Fact]
    public void A_share_silent_for_a_year_is_left_out() =>
        Assert.Contains("no trade since", StockHistory.Doubt(Days(10, 11), 11, Start.AddYears(2)));

    [Fact]
    public void A_share_we_have_nothing_of_takes_every_day() => Assert.Equal(Days(10, 11), HistoryComparer.Compare([], Days(10, 11)).Missing);

    [Fact]
    public void Only_the_missing_days_are_added()
    {
        var result = HistoryComparer.Compare([Day(0, 10), Day(3, 12)], Days(10, 11, 11.5m, 12.01m, 13));

        Assert.Equal([Day(1, 11), Day(2, 11.5m), Day(4, 13)], result.Missing);
        Assert.Empty(result.OtherLevel);
    }

    [Fact]
    public void The_last_close_must_be_the_price_we_hold()
    {
        Assert.Null(StockHistory.Doubt(Days(10, 11), 11, Start.AddDays(1)));
        Assert.Null(StockHistory.Doubt(Days(10, 11), 11, Start.AddDays(20)));
        Assert.Null(StockHistory.Doubt(Days(10, 11), 12, Start.AddDays(2)));
        Assert.Contains("our price", StockHistory.Doubt(Days(10, 11), 12, Start.AddDays(1)));
        Assert.Contains("our price", StockHistory.Doubt(Days(10, 11), 1.1m, Start.AddDays(1)));
        Assert.Contains("after our price", StockHistory.Doubt(Days(10, 11), 10, Start.AddDays(-1)));
        Assert.Contains("no finished days", StockHistory.Doubt([], 10, Start));
    }

    private static PricePoint Day(int after, decimal price) => new(Start.AddDays(after), price);

    private static List<PricePoint> Days(params decimal[] prices) => [.. prices.Select((price, i) => Day(i, price))];
}
