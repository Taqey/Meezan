using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Scraping.Services;

/// <summary>
/// Pure Graham Number valuation model: sqrt(22.5 * EPS * BookValue).
/// </summary>
public static class GrahamFairValueModel
{
    public static decimal? ComputeValue(decimal? eps, decimal? bookValue)
    {
        if (!eps.HasValue || !bookValue.HasValue || eps.Value <= 0 || bookValue.Value <= 0)
            return null;

        double grahamSq = 22.5 * (double)eps.Value * (double)bookValue.Value;
        return grahamSq > 0 ? (decimal)Math.Sqrt(grahamSq) : null;
    }

    public static FairValueResult ComputeGrahamOnly(
        ScrapedMarketDataValues v,
        decimal? currentPrice)
    {
        var grahamValue = ComputeValue(v.Eps, v.BookValue);
        if (!grahamValue.HasValue)
            return FairValueResult.Unavailable(methodsUsed: 0, methodsExcluded: 0, methods: null);

        var methodResults = new List<FairValueMethodResult>
        {
            new("Graham", grahamValue.Value, IsOutlier: false)
        };

        if (!currentPrice.HasValue || currentPrice.Value <= 0)
            return FairValueResult.Unavailable(1, 0, methodResults);

        var (diffAbs, diffPct, comparison) = FairValueAggregator.ComputePremium(grahamValue.Value, currentPrice);

        return new FairValueResult(
            FairValue: grahamValue.Value,
            Comparison: comparison,
            DiffAbs: diffAbs,
            DiffPct: diffPct,
            MethodsUsedCount: 1,
            MethodsExcludedCount: 0,
            Confidence: ValuationConfidence.Low,
            Methods: methodResults);
    }
}
