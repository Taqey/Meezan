using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.UnitTests.Application;

public sealed class IndexHistoryTests
{
    private static readonly DateOnly Day = new(2026, 12, 23);

    /// <summary>EGX 100 EWI once stood in a file for EGX 100, 18% above it.</summary>
    [Fact]
    public void Another_index_is_not_taken_for_ours()
    {
        List<PricePoint> closes = [new(Day.AddDays(-1), 26000), new(Day, 26137)];

        Assert.Contains("we show 22149.7", IndexHistory.Doubt(closes, 22149.7m, Day));
        Assert.Null(IndexHistory.Doubt(closes, 26100, Day));
        Assert.Null(IndexHistory.Doubt(closes, 26000, Day.AddDays(-1)));
        Assert.NotNull(IndexHistory.Doubt([], 26000, Day));
        Assert.NotNull(IndexHistory.Doubt(closes, null, null));
    }
}
