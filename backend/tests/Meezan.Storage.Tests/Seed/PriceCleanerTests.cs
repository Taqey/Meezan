using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Admin.Sync.Helpers;
using Meezan.Seed.Market;

namespace Meezan.Storage.Tests.Seed;

public sealed class PriceCleanerTests
{
    private readonly List<string> _report = [];

    [Fact]
    public void A_price_nobody_agrees_with_is_dropped()
    {
        Assert.Equal([817.01m, 773.89m, 780m], Drop(PriceCleaner.MovingLimit, 817.01m, 10.5m, 773.89m, 780m));
        Assert.Contains("10.5 on 2026-01-02", Assert.Single(_report));
    }

    [Fact]
    public void A_few_wrong_days_in_a_row_are_dropped_together() =>
        Assert.Equal([1.97m, 2.0261m], Drop(PriceCleaner.MovingLimit, 1.97m, 10m, 10.5m, 11m, 2.0261m));

    [Fact]
    public void A_wrong_first_price_is_dropped() =>
        Assert.Equal([1.009m, 1.01m, 1.02m, 1.01m, 1.03m, 1.04m], Drop(PriceCleaner.MovingLimit, 25.5m, 1.009m, 1.01m, 1.02m, 1.01m, 1.03m, 1.04m));

    [Fact]
    public void A_split_stays_and_is_reported()
    {
        decimal[] split = [2150, 2159, 1083, 1085, 1090, 1091, 1092, 1093];
        Assert.Equal(split, Drop(PriceCleaner.MovingLimit, split));
        Assert.Empty(_report);
        PriceCleaner.ReportUnexplained(Days(split), PriceCleaner.MovingLimit, _report.Add);
        Assert.Contains("REVIEW: unexplained drop from 2159", Assert.Single(_report));
    }

    [Fact]
    public void Money_market_funds_have_a_tighter_limit_than_shares()
    {
        decimal[] prices = [100, 100.1m, 105, 100.2m, 100.3m, 100.4m, 100.5m, 100.6m];
        Assert.Equal(prices, Drop(PriceCleaner.MovingLimit, prices));
        Assert.Equal([100, 100.1m, 100.2m, 100.3m, 100.4m, 100.5m, 100.6m], Drop(PriceCleaner.SteadyLimit, prices));
    }

    [Fact]
    public void A_fixed_income_fund_that_really_moves_keeps_its_prices()
    {
        decimal[] prices = [6.0m, 6.1m, 6.3m, 6.1m, 6.2m, 6.3m, 6.25m, 6.35m];
        Assert.Equal(prices, Drop(PriceCleaner.SteadyLimit, prices));
    }

    [Fact]
    public void Prices_in_piasters_become_pounds() =>
        Assert.Equal([1.1507m, 1.1395m, 1.1355m], PriceCleaner.FixUnits(Days(115.07m, 1.1395m, 113.55m), 1.15m, _report.Add).Select(x => x.Price));

    [Theory]
    [InlineData("وثيقة واحدة", "EGP", "وثيقة واحدة", "1 unit")]
    [InlineData("10 وثائق ", "EGP", "10 وثائق", "10 units")]
    [InlineData("100 وثيقة", "EGP", "100 وثيقة", "100 units")]
    [InlineData("10,000 ج.م", "EGP", "10,000 جنيه", "10,000 EGP")]
    [InlineData("10000 ج.م", "EGP", "10,000 جنيه", "10,000 EGP")]
    [InlineData("5000 يورو", "EUR", "5,000 يورو", "5,000 EUR")]
    [InlineData("بدون حد أدني", "EGP", "من غير حد أدنى", "No minimum")]
    [InlineData(null, "EGP", null, null)]
    public void Minimum_investment_has_one_form_per_language(string? source, string currency, string? arabic, string? english) =>
        Assert.Equal((arabic, english), MinimumInvestment.Read(source, currency));

    private List<decimal> Drop(decimal limit, params decimal[] prices)
    {
        _report.Clear();
        return [.. PriceCleaner.DropSpikes(Days(prices), limit, _report.Add).Select(x => x.Price)];
    }

    private static List<PricePoint> Days(params decimal[] prices) => [.. prices.Select((price, i) => new PricePoint(new DateOnly(2026, 1, 1).AddDays(i), price))];
}
