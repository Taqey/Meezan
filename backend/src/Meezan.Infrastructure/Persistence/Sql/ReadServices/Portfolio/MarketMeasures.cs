using Meezan.Application.Features.Portfolio.Common.Models;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Portfolio;

internal static class MarketMeasures
{
    private const string Pound = "EGP";
    private const int TradingDaysPerYear = 250;
    private const int MinReturns = 30;
    private const int WindowMonths = 60;
    private const double MaxCorrelation = 0.95;

    /// <summary>
    /// Computes risk and return metrics on a unified common-date window (up to 5 years) across the selected stocks and EGX100,
    /// using simple returns, sample variance (n - 1), sample covariance (n - 1), and average pairwise correlation.
    /// </summary>
    public static PortfolioRisk? BuildForSelection(IReadOnlyCollection<string> tickers, MarketHistory history)
    {
        if (history.Index.Count < MinReturns + 1 || StockStatistics.HasBreak(history.Index)) return null;

        var indexMap = ToDayMap(history.Index);
        var refused = new Dictionary<string, StockRefusal>(StringComparer.OrdinalIgnoreCase);
        var candidates = new List<(string Ticker, decimal Price, Dictionary<DateOnly, double> Prices)>();

        foreach (var ticker in tickers)
        {
            if (!history.Quotes.TryGetValue(ticker, out var quote))
            {
                refused[ticker] = StockRefusal.NoHistory;
                continue;
            }

            if (quote.Currency != Pound)
            {
                refused[ticker] = StockRefusal.ForeignCurrency;
                continue;
            }

            if (!history.Shares.TryGetValue(ticker, out var closes) || closes.Count == 0)
            {
                refused[ticker] = StockRefusal.NoHistory;
                continue;
            }

            if (StockStatistics.HasBreak(closes))
            {
                refused[ticker] = StockRefusal.BrokenHistory;
                continue;
            }

            var map = ToDayMap(closes);
            if (map.Keys.Count(indexMap.ContainsKey) < MinReturns + 1)
            {
                refused[ticker] = StockRefusal.ShortHistory;
                continue;
            }

            candidates.Add((ticker, quote.Price, map));
        }

        if (candidates.Count == 0) return new([], 0, 0, refused);

        var common = CommonDates(indexMap, candidates);
        if (common.Count < MinReturns + 1)
        {
            foreach (var c in candidates) refused[c.Ticker] = StockRefusal.ShortHistory;
            return new([], 0, 0, refused);
        }

        var end = common[^1];
        var cap = end.AddMonths(-WindowMonths);
        var start = common[0] > cap ? common[0] : cap;
        var dates = common.Where(d => d >= start && d <= end).ToList();
        if (dates.Count < MinReturns + 1)
        {
            foreach (var c in candidates) refused[c.Ticker] = StockRefusal.ShortHistory;
            return new([], 0, 0, refused);
        }

        var rm = SimpleReturns(dates, indexMap);
        var vm = SampleVariance(rm);
        if (!(vm > 0)) return null;

        var measured = new List<StockRisk>(candidates.Count);
        var allReturns = new List<double[]>(candidates.Count);
        var allSds = new List<double>(candidates.Count);

        foreach (var (ticker, price, map) in candidates)
        {
            var ri = SimpleReturns(dates, map);
            var rbi = Mean(ri);
            var vi = SampleVariance(ri);
            var sd = vi > 0 ? Math.Sqrt(vi) : 0;
            var cv = SampleCovariance(ri, rm);
            var beta = cv / vm;
            var sei = Math.Max(0, vi - beta * beta * vm);

            measured.Add(new(ticker, price, rbi * TradingDaysPerYear, sd * Math.Sqrt(TradingDaysPerYear), beta, sei * TradingDaysPerYear));
            allReturns.Add(ri);
            allSds.Add(sd);
        }

        var rho = AveragePairwiseCorrelation(allReturns, allSds);
        return new(measured, vm * TradingDaysPerYear, rho, refused);
    }

    private static Dictionary<DateOnly, double> ToDayMap(IReadOnlyList<(DateOnly Day, double Price)> series)
    {
        var map = new Dictionary<DateOnly, double>(series.Count);
        foreach (var (day, price) in series) map[day] = price;
        return map;
    }

    private static List<DateOnly> CommonDates(Dictionary<DateOnly, double> index, List<(string Ticker, decimal Price, Dictionary<DateOnly, double> Prices)> candidates)
    {
        var common = new HashSet<DateOnly>(index.Keys);
        foreach (var c in candidates) common.IntersectWith(c.Prices.Keys);
        var sorted = common.ToList();
        sorted.Sort();
        return sorted;
    }

    private static double[] SimpleReturns(List<DateOnly> dates, Dictionary<DateOnly, double> prices)
    {
        var returns = new double[dates.Count - 1];
        for (var i = 1; i < dates.Count; i++) returns[i - 1] = prices[dates[i]] / prices[dates[i - 1]] - 1d;
        return returns;
    }

    private static double Mean(double[] values)
    {
        double sum = 0;
        for (var i = 0; i < values.Length; i++) sum += values[i];
        return sum / values.Length;
    }

    private static double SampleVariance(double[] values)
    {
        if (values.Length < 2) return 0;
        var mean = Mean(values);
        double sum = 0;
        for (var i = 0; i < values.Length; i++)
        {
            var diff = values[i] - mean;
            sum += diff * diff;
        }

        return sum / (values.Length - 1);
    }

    private static double SampleCovariance(double[] a, double[] b)
    {
        if (a.Length < 2 || a.Length != b.Length) return 0;
        var meanA = Mean(a);
        var meanB = Mean(b);
        double sum = 0;
        for (var i = 0; i < a.Length; i++) sum += (a[i] - meanA) * (b[i] - meanB);
        return sum / (a.Length - 1);
    }

    private static double AveragePairwiseCorrelation(List<double[]> returns, List<double> sds)
    {
        double sum = 0;
        var count = 0;
        for (var i = 0; i < returns.Count; i++)
        {
            if (!(sds[i] > 0)) continue;
            for (var j = i + 1; j < returns.Count; j++)
            {
                if (!(sds[j] > 0)) continue;
                var corr = SampleCovariance(returns[i], returns[j]) / (sds[i] * sds[j]);
                if (double.IsFinite(corr))
                {
                    sum += corr;
                    count++;
                }
            }
        }

        return count == 0 ? 0 : Math.Clamp(sum / count, 0, MaxCorrelation);
    }
}
