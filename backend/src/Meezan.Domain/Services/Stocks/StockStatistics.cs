namespace Meezan.Domain.Services.Stocks;

/// <summary>Return, volatility and beta of a stock from its daily prices, for the single-index model.</summary>
public static class StockStatistics
{
    /// <summary>About half a year of trading; less says little about a stock.</summary>
    public const int MinReturns = 120;

    /// <summary>The daily return of the market: the plain average of the stocks that traded that day.</summary>
    public static Dictionary<DateOnly, double> Market(IEnumerable<IReadOnlyList<(DateOnly Day, double Price)>> stocks) =>
        stocks.SelectMany(Returns).GroupBy(r => r.Day).ToDictionary(day => day.Key, day => day.Average(r => r.Change));

    /// <summary>Null when the history is too short.</summary>
    public static StockRisk? Measure(string ticker, decimal price, IReadOnlyList<(DateOnly Day, double Price)> prices, IReadOnlyDictionary<DateOnly, double> market)
    {
        var pairs = Returns(prices).Where(r => market.ContainsKey(r.Day)).Select(r => (Own: r.Change, Market: market[r.Day])).ToList();
        if (pairs.Count < MinReturns) return null;

        var perYear = PerYear(prices[0].Day, prices[^1].Day, prices.Count);
        var (mean, marketMean) = (pairs.Average(p => p.Own), pairs.Average(p => p.Market));
        var marketVariance = pairs.Average(p => Square(p.Market - marketMean));
        var variance = pairs.Average(p => Square(p.Own - mean));
        var beta = marketVariance > 0 ? pairs.Average(p => (p.Own - mean) * (p.Market - marketMean)) / marketVariance : 0;
        var residual = Math.Max(1e-9, variance - beta * beta * marketVariance);
        return new(ticker, price, mean * perYear, Math.Sqrt(variance * perYear), beta, residual * perYear);
    }

    public static double YearlyVariance(IReadOnlyDictionary<DateOnly, double> market)
    {
        if (market.Count < 2) return 0;
        var mean = market.Values.Average();
        return market.Values.Average(r => Square(r - mean)) * PerYear(market.Keys.Min(), market.Keys.Max(), market.Count);
    }

    private static IEnumerable<(DateOnly Day, double Change)> Returns(IReadOnlyList<(DateOnly Day, double Price)> prices)
    {
        for (var i = 1; i < prices.Count; i++) yield return (prices[i].Day, prices[i].Price / prices[i - 1].Price - 1);
    }

    private static double PerYear(DateOnly first, DateOnly last, int count) => count / Math.Max(1d / 365.25, (last.DayNumber - first.DayNumber) / 365.25);

    private static double Square(double value) => value * value;
}
