using Meezan.Domain.Services.Stocks;

namespace Meezan.UnitTests.Domain;

public sealed class StockStatisticsTests
{
    private static readonly DateOnly First = new(2024, 1, 1);

    [Fact]
    public void A_stock_that_moves_twice_the_market_has_a_beta_of_two()
    {
        var market = Enumerable.Range(0, 400).ToDictionary(i => First.AddDays(i + 1), i => i % 2 == 0 ? 0.01 : -0.008);
        var prices = Compound(market.Values.Select(r => 2 * r));

        var risk = StockStatistics.Measure("AAA", 10, prices, market)!;

        Assert.Equal(2, risk.Beta, 6);
        Assert.Equal(0, risk.ResidualVariance, 6);
        // Mean daily return 0.2%, about 366 observations a year on consecutive days.
        Assert.InRange(risk.ExpectedReturn, 0.72, 0.74);
    }

    [Fact]
    public void A_short_history_is_not_measured()
    {
        var market = Enumerable.Range(0, 100).ToDictionary(i => First.AddDays(i + 1), _ => 0.01);
        Assert.Null(StockStatistics.Measure("AAA", 10, Compound(market.Values), market));
    }

    [Fact]
    public void The_market_is_the_average_of_the_stocks_that_traded()
    {
        var market = StockStatistics.Market([
            [(First, 100), (First.AddDays(1), 110)],
            [(First, 100), (First.AddDays(1), 90), (First.AddDays(2), 99)]]);

        Assert.Equal(0, market[First.AddDays(1)], 9);
        Assert.Equal(0.1, market[First.AddDays(2)], 9);
    }

    private static List<(DateOnly Day, double Price)> Compound(IEnumerable<double> returns)
    {
        var prices = new List<(DateOnly, double)> { (First, 100) };
        foreach (var change in returns) prices.Add((prices[^1].Item1.AddDays(1), prices[^1].Item2 * (1 + change)));
        return prices;
    }
}
