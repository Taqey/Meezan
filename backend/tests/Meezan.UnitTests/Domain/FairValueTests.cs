using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.UnitTests.Domain;

public sealed class FairValueTests
{
    private static readonly FairValueInput Stock = new(Price: 50, Pe: 10, Peg: 0.8m, EarningsGrowthPct: 12, Eps: 5, Bvps: 20, IsDollar: false);

    [Fact]
    public void Peg_comes_first_and_graham_follows()
    {
        var values = FairValue.Calculate(Stock);

        // 50 ÷ 0.8 = 62.5, and √(22.5 × 5 × 20) = 47.43.
        Assert.Equal([new(FairMethod.Peg, 62.5m, -20), new(FairMethod.Graham, 47.43m, 5.4m)], values);
    }

    [Theory]
    [InlineData(-0.8, 12.0)]
    [InlineData(0.8, -12.0)]
    [InlineData(null, 12.0)]
    [InlineData(0.8, null)]
    public void Graham_alone_when_peg_or_growth_is_not_positive(double? peg, double? growth)
    {
        var values = FairValue.Calculate(Stock with { Peg = (decimal?)peg, EarningsGrowthPct = (decimal?)growth });

        Assert.Equal(FairMethod.Graham, Assert.Single(values).Method);
    }

    [Theory]
    [InlineData(-5, 20)]
    [InlineData(5, -20)]
    public void A_loss_or_negative_book_value_has_no_graham_value(double eps, double bvps) =>
        Assert.Empty(FairValue.Calculate(Stock with { Peg = null, Eps = (decimal)eps, Bvps = (decimal)bvps }));

    [Fact]
    public void A_pe_under_one_means_the_units_differ() => Assert.Empty(FairValue.Calculate(Stock with { Pe = 0.4m }));

    [Fact]
    public void A_dollar_share_has_no_ratio() => Assert.Empty(FairValue.Calculate(Stock with { IsDollar = true }));

    [Fact]
    public void No_price_no_value() => Assert.Empty(FairValue.Calculate(Stock with { Price = null }));
}
