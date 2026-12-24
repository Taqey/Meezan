using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Services.Shariah;

namespace Meezan.UnitTests.Domain;

public sealed class ShariahStandardsTests
{
    [Theory]
    [InlineData(8.5, 0, "egx33,dfm,klsi,scholars")]
    [InlineData(4, 13.5, "egx33,dfm,aaoifi,sp,klsi,scholars")]
    [InlineData(4, 31, "egx33,sp,klsi,scholars")]
    [InlineData(4, 45, "scholars")]
    [InlineData(26.25, 26.25, "")]
    [InlineData(4, 51, "")]
    [InlineData(33, 17.1, "")]
    [InlineData(0.89, 34.12, "scholars")]
    [InlineData(5, 30, "egx33,dfm,aaoifi,sp,klsi,scholars")]
    [InlineData(5.01, 30.01, "egx33,klsi,scholars")]
    [InlineData(20, 50, "scholars")]
    [InlineData(20.01, 10, "")]
    public void Names_the_standards_that_pass(double income, double debt, string expected) =>
        Assert.Equal(expected, string.Join(",", ShariahStandards.Check((decimal)income, (decimal)debt).Where(x => x.Result == OpinionState.Compliant).Select(x => x.Standard.Key)));

    [Theory]
    [InlineData(null, 5.0)]
    [InlineData(5.0, null)]
    [InlineData(null, null)]
    public void A_missing_ratio_decides_nothing(double? income, double? debt) => Assert.All(ShariahStandards.Check((decimal?)income, (decimal?)debt), x => Assert.Equal(OpinionState.Unknown, x.Result));
}
