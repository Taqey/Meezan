using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.UnitTests.Domain;

public sealed class PriceChartTests
{
    private static readonly DateOnly Last = new(2026, 12, 23);
    private static readonly DateOnly Before = new(2026, 12, 22);

    [Fact]
    public void A_range_starts_at_its_first_day_and_measures_the_change()
    {
        var chart = PriceChart.Build(ChartSpan.Month, [new(2026, 11, 1), new(2026, 11, 25), new(2026, 12, 10), Last], [999, 100, 90, 110])!;

        Assert.Equal([100, 90, 110], chart.Values);
        Assert.Equal((10, 90, 110), (chart.ChangePct, chart.Low, chart.High));
    }

    [Fact]
    public void Five_years_never_send_more_than_250_points_and_keep_both_ends_and_extremes()
    {
        var days = Enumerable.Range(0, 1300).Select(i => Last.AddDays(i - 1299)).ToArray();
        var values = Enumerable.Range(0, 1300).Select(i => i == 777 ? 5000m : i == 333 ? 1m : 100m + i).ToArray();

        var chart = PriceChart.Build(ChartSpan.FiveYears, days, values)!;

        Assert.InRange(chart.Days.Count, 200, 250);
        Assert.Equal((days[0], Last), (chart.Days[0], chart.Days[^1]));
        Assert.Contains(5000m, chart.Values);
        Assert.Contains(1m, chart.Values);
        Assert.Equal((1, 5000), (chart.Low, chart.High));
        Assert.Equal(chart.Days.Order(), chart.Days);
    }

    [Fact]
    public void The_day_range_compares_the_last_two_prices()
    {
        var chart = PriceChart.Build(ChartSpan.Day, [new(2026, 12, 1), new(2026, 12, 22), Last], [1, 100, 105])!;

        Assert.Equal([100, 105], chart.Values);
        Assert.Equal(5, chart.ChangePct);
    }

    [Fact]
    public void One_price_is_not_a_chart()
    {
        Assert.Null(PriceChart.Build(ChartSpan.Week, [Last], [100]));
        Assert.Null(PriceChart.Build(ChartSpan.Week, [], []));
        Assert.Null(PriceChart.Build(ChartSpan.Week, [new(2026, 1, 1), Last], [100, 101]));
    }

    [Fact]
    public void Only_ranges_the_history_covers_are_offered()
    {
        Assert.Equal([ChartSpan.Day, ChartSpan.Week, ChartSpan.Month], PriceChart.Offered(new(2026, 11, 20), Before, Last));
        Assert.Equal(
            [ChartSpan.Day, ChartSpan.Week, ChartSpan.Month, ChartSpan.SixMonths, ChartSpan.ThisYear, ChartSpan.Year],
            PriceChart.Offered(new(2025, 12, 1), Before, Last));
        Assert.Equal(8, PriceChart.Offered(new(2020, 1, 1), Before, Last).Count);
        Assert.Empty(PriceChart.Offered(Last, Last, Last));
    }

    [Fact]
    public void A_range_with_only_the_last_price_in_it_is_not_offered()
    {
        var days = new DateOnly[] { new(2020, 1, 1), new(2026, 11, 4), Last };
        var offered = PriceChart.Offered(days[0], days[1], Last);

        Assert.DoesNotContain(ChartSpan.Week, offered);
        Assert.DoesNotContain(ChartSpan.Month, offered);
        Assert.Contains(ChartSpan.SixMonths, offered);
        Assert.All(offered, span => Assert.NotNull(PriceChart.Build(span, days, [1, 2, 3])));
    }
}
