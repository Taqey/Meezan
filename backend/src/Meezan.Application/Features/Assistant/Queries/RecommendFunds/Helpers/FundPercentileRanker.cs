namespace Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;

public static class FundPercentileRanker
{
    public static decimal ComputePercentileRank(decimal value, IReadOnlyList<decimal> peers)
    {
        if (peers.Count <= 1)
            return 50m;

        var below = peers.Count(p => p < value);
        var equal = peers.Count(p => p == value);
        return ((below + 0.5m * Math.Max(0, equal - 1)) / (peers.Count - 1)) * 100m;
    }
}
