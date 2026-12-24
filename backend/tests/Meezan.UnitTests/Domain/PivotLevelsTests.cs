using Meezan.Domain.Services.Stocks;

namespace Meezan.UnitTests.Domain;

public sealed class PivotLevelsTests
{
    [Fact]
    public void Follows_the_classic_formula() => Assert.Equal(new PivotLevelsResult(68.63m, 68.88m, 69.31m, 69.56m, 69.99m), PivotLevels.Calculate(69.74m, 69.06m, 69.13m));

    [Fact]
    public void Penny_shares_keep_four_digits() => Assert.Equal(new PivotLevelsResult(0.2403m, 0.2437m, 0.2463m, 0.2497m, 0.2523m), PivotLevels.Calculate(0.249m, 0.243m, 0.247m));

    [Theory]
    [InlineData(null, 1.0, 1.0)]
    [InlineData(1.0, 2.0, 1.0)]
    [InlineData(3.0, 2.0, 4.0)]
    [InlineData(3.0, 0.0, 2.0)]
    public void Missing_or_contradicting_numbers_give_nothing(double? high, double low, double close) => Assert.Null(PivotLevels.Calculate((decimal?)high, (decimal)low, (decimal)close));
}
