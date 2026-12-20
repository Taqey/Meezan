using Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;

namespace Meezan.Infrastructure.Tests.Features.Assistant;

public sealed class FundPercentileRankerTests
{
    [Fact]
    public void ComputePercentileRank_Returns50_WhenSingleOrNoPeers()
    {
        Assert.Equal(50m, FundPercentileRanker.ComputePercentileRank(10m, []));
        Assert.Equal(50m, FundPercentileRanker.ComputePercentileRank(10m, [10m]));
    }

    [Fact]
    public void ComputePercentileRank_ReturnsZeroForMin_AndHundredForMax()
    {
        var peers = new decimal[] { 10m, 20m, 30m, 40m, 50m };

        Assert.Equal(0m, FundPercentileRanker.ComputePercentileRank(10m, peers));
        Assert.Equal(50m, FundPercentileRanker.ComputePercentileRank(30m, peers));
        Assert.Equal(100m, FundPercentileRanker.ComputePercentileRank(50m, peers));
    }

    [Fact]
    public void ComputePercentileRank_SplitsTiesEvenly()
    {
        var peers = new decimal[] { 10m, 20m, 20m, 30m };

        // below=1, equal=2 -> (1 + 0.5*1) / 3 * 100 = 50
        Assert.Equal(50m, FundPercentileRanker.ComputePercentileRank(20m, peers));
    }
}
