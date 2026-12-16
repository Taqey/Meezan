using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Scraping.Services;

/// <summary>
/// Resolves valuation inputs and builds Fair Value snapshots for scraped stocks.
/// </summary>
public static class StockScrapeValuationResolver
{
    public static StockScrapedSnapshot BuildSnapshot(
        RawStockScrape raw,
        FairValueCalculator.SectorMedians? sectorMedians)
    {
        StockFairValue? fvEntity = null;
        List<StockFairValueMethod>? fvMethods = null;

        var values = GetValuationSource(raw);
        if (raw.MarketData is not null)
        {
            var inputValues = new FairValueCalculator.ScrapedMarketDataValues(
                Eps: values.Eps,
                PeRatio: values.PeRatio,
                BookValue: values.BookValue,
                PbRatio: values.PbRatio);

            var grahamResult = FairValueCalculator.ComputeGrahamOnly(inputValues, values.ClosingPrice);
            var individualMethods = FairValueCalculator.ComputeIndividualMethods(
                inputValues,
                sectorMedians,
                raw.Stock.SectorId);

            fvEntity = new StockFairValue
            {
                StockId = raw.Stock.Id,
                FairValue = grahamResult.FairValue,
                PriceComparison = grahamResult.Comparison,
                FairValueDiff = grahamResult.DiffAbs,
                FairValueDiffPct = grahamResult.DiffPct,
                MethodsUsedCount = grahamResult.MethodsUsedCount,
                MethodsExcludedCount = grahamResult.MethodsExcludedCount,
                Confidence = grahamResult.Confidence,
                ComputedAt = DateTime.UtcNow
            };

            fvMethods = individualMethods.Select(m => new StockFairValueMethod
            {
                MethodName = m.Name,
                EstimatedValue = m.Value,
                IsOutlier = m.IsOutlier
            }).ToList();
        }

        return new StockScrapedSnapshot(
            StockId: raw.Stock.Id,
            Ticker: raw.Stock.Ticker,
            MarketData: raw.MarketData,
            FairValue: fvEntity,
            FairValueMethods: fvMethods,
            SupportResistance: raw.SupportResistance);
    }

    public static double? ComputeListMedian(IReadOnlyList<double> values)
    {
        if (values.Count == 0) return null;
        var sorted = values.OrderBy(v => v).ToList();
        int mid = sorted.Count / 2;
        return sorted.Count % 2 == 1
            ? sorted[mid]
            : (sorted[mid - 1] + sorted[mid]) / 2.0;
    }

    public static decimal? CalculateRatio(decimal? numerator, decimal? denominator)
    {
        if (!numerator.HasValue || !denominator.HasValue || denominator.Value <= 0)
            return null;

        return Math.Round(numerator.Value / denominator.Value, 4, MidpointRounding.AwayFromZero);
    }

    public static bool HasAnyValuationValue(RawStockScrape raw) => GetValuationSource(raw).HasAnyValue;

    public static FairValueCalculator.SectorPeerData ToPeerData(RawStockScrape raw)
    {
        var values = GetValuationSource(raw);
        return new FairValueCalculator.SectorPeerData(
            StockId: raw.Stock.Id,
            SectorId: raw.Stock.SectorId,
            PeRatio: values.PeRatio,
            PbRatio: values.PbRatio);
    }

    private static ValuationValues GetValuationSource(RawStockScrape raw)
    {
        var md = raw.MarketData;
        var existing = raw.Stock.MarketData;
        return new ValuationValues(
            Eps: md?.Eps ?? existing?.Eps,
            PeRatio: md?.PeRatio ?? existing?.PeRatio,
            BookValue: md?.BookValue ?? existing?.BookValue,
            PbRatio: md?.PbRatio ?? existing?.PbRatio,
            ClosingPrice: md?.ClosingPrice ?? existing?.ClosingPrice);
    }

    private sealed record ValuationValues(
        decimal? Eps,
        decimal? PeRatio,
        decimal? BookValue,
        decimal? PbRatio,
        decimal? ClosingPrice)
    {
        public bool HasAnyValue =>
            Eps.HasValue ||
            PeRatio.HasValue ||
            BookValue.HasValue ||
            PbRatio.HasValue ||
            ClosingPrice.HasValue;
    }
}
