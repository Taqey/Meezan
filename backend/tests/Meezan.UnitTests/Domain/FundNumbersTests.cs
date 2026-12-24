using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Funds;
using Meezan.Domain.Services.Stocks;

namespace Meezan.UnitTests.Domain;

public sealed class FundNumbersTests
{
    private static readonly DateOnly Last = new(2026, 11, 4);
    private static readonly DateTime Now = new(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(ChartSpan.Year)]
    [InlineData(ChartSpan.ThreeYears)]
    public void The_return_is_the_number_of_the_chart(ChartSpan span)
    {
        var (days, values) = History(1200);
        var fund = new FundPerformance { Return1Y = 60.1m, Return3Y = 370, Return1YSource = ReturnSource.Provider, Return3YSource = ReturnSource.Provider };

        FundNumbers.Refresh(fund, days, values, Now);

        // The chart reads only its own range from the store.
        var from = days.FindIndex(x => x >= PriceChart.From(span, Last));
        var chart = PriceChart.Build(span, days[from..], values[from..])!;
        Assert.Equal((chart.ChangePct, ReturnSource.History), span == ChartSpan.Year ? (fund.Return1Y!.Value, fund.Return1YSource!.Value) : (fund.Return3Y!.Value, fund.Return3YSource!.Value));
        Assert.Equal((values[^1], Last), (fund.Price, fund.PriceOn));
    }

    [Fact]
    public void A_short_history_keeps_the_number_of_the_source()
    {
        var (days, values) = History(500);
        var fund = new FundPerformance { Return1Y = 60.1m, Return3Y = 370, Return1YSource = ReturnSource.Provider, Return3YSource = ReturnSource.Provider };

        FundNumbers.Refresh(fund, days, values, Now);

        Assert.Equal(ReturnSource.History, fund.Return1YSource);
        Assert.Equal((370m, ReturnSource.Provider), (fund.Return3Y, fund.Return3YSource));
    }

    [Fact]
    public void This_year_starts_at_its_first_price_and_the_three_months_at_theirs()
    {
        var (days, values) = History(500);
        var fund = new FundPerformance();

        FundNumbers.Refresh(fund, days, values, Now);

        Assert.Equal((From(new(2026, 1, 1)), From(new(2026, 8, 4)), From(Last.AddDays(-182))), (fund.ReturnYtd, fund.Return3M, fund.Return6M));

        decimal From(DateOnly day) => decimal.Round((values[^1] / values[days.IndexOf(day)] - 1) * 100, 1, MidpointRounding.AwayFromZero);
    }

    [Fact]
    public void A_fund_that_began_this_year_counts_from_its_first_price_and_has_no_older_range()
    {
        var (days, values) = History(60);
        var fund = new FundPerformance { Consistency = 60, Volatility = 20 };

        FundNumbers.Refresh(fund, days, values, Now);

        Assert.Equal((decimal.Round((values[^1] / values[0] - 1) * 100, 1, MidpointRounding.AwayFromZero), null, null, null), (fund.ReturnYtd, fund.Return3M, fund.Return6M, fund.Score));
    }

    [Fact]
    public void The_rank_uses_the_same_three_years_as_the_page()
    {
        var (days, values) = History(1200);
        var fund = new FundPerformance { Consistency = 60, Volatility = 20 };

        FundNumbers.Refresh(fund, days, values, Now);

        Assert.Equal(FundNumbers.Over(ChartSpan.ThisYear, days, values)!.Value + fund.Return3Y!.Value / 3 + 40, fund.Score);
        Assert.Null(FundNumbers.FairScore(null, 30, 60, 20));
        Assert.Equal(50, FundNumbers.FairScore(10, null, 60, 20));
    }

    private static (List<DateOnly> Days, List<decimal> Values) History(int count)
    {
        var days = Enumerable.Range(0, count).Select(back => Last.AddDays(back - count + 1)).ToList();
        return (days, [.. days.Select((_, i) => 10 + i * 0.013m + i % 7 * 0.05m)]);
    }
}
