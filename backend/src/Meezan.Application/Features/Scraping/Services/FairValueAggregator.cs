using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Scraping.Services;

/// <summary>
/// Computes premium/discount vs fair value and aggregates multiple method estimates with IQR outlier filtering.
/// </summary>
public static class FairValueAggregator
{
    private const double PriceTolerancePct = 0.02;

    public static (decimal? DiffAbs, decimal? DiffPct, PriceComparison Comparison) ComputePremium(
        decimal? fairValue,
        decimal? currentPrice)
    {
        if (!fairValue.HasValue || fairValue.Value <= 0
            || !currentPrice.HasValue || currentPrice.Value <= 0)
        {
            return (null, null, PriceComparison.Unavailable);
        }

        var diffAbs = currentPrice.Value - fairValue.Value;
        var diffPct = diffAbs / fairValue.Value * 100m;

        var tolerance = (decimal)PriceTolerancePct;
        var comparison = currentPrice.Value > fairValue.Value * (1 + tolerance)
            ? PriceComparison.Expensive
            : currentPrice.Value < fairValue.Value * (1 - tolerance)
                ? PriceComparison.Cheap
                : PriceComparison.Fair;

        return (diffAbs, diffPct, comparison);
    }

    public static FairValueResult Compute(
        List<(string Name, decimal Value)> estimates,
        decimal? currentPrice)
    {
        if (estimates.Count == 0)
            return FairValueResult.Unavailable();

        List<(string Name, decimal Value)> included;
        List<(string Name, decimal Value)> excluded;

        if (estimates.Count == 1)
        {
            included = estimates;
            excluded = [];
        }
        else
        {
            var (lower, upper) = SectorPeerMedianCalculator.ComputeIqrBounds(
                estimates.Select(e => (double)e.Value).ToList());

            included = estimates
                .Where(e => (double)e.Value >= lower && (double)e.Value <= upper)
                .ToList();

            excluded = estimates.Except(included).ToList();

            if (included.Count == 0)
            {
                included = estimates;
                excluded = [];
            }
        }

        var methodResults = estimates.Select(e => new FairValueMethodResult(
            e.Name,
            e.Value,
            IsOutlier: excluded.Any(ex => ex.Name == e.Name))).ToList();

        if (included.Count == 0)
            return FairValueResult.Unavailable(0, excluded.Count, methodResults);

        var fairValue = (decimal)included.Select(e => (double)e.Value).Average();

        if (!currentPrice.HasValue || currentPrice.Value <= 0)
            return FairValueResult.Unavailable(included.Count, excluded.Count, methodResults);

        var (diffAbs, diffPct, comparison) = ComputePremium(fairValue, currentPrice);

        var confidence = included.Count switch
        {
            >= 3 => ValuationConfidence.High,
            2 => ValuationConfidence.Medium,
            1 => ValuationConfidence.Low,
            _ => ValuationConfidence.None
        };

        return new FairValueResult(
            FairValue: fairValue,
            Comparison: comparison,
            DiffAbs: diffAbs,
            DiffPct: diffPct,
            MethodsUsedCount: included.Count,
            MethodsExcludedCount: excluded.Count,
            Confidence: confidence,
            Methods: methodResults);
    }
}
