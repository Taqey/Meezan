namespace Meezan.Domain.Services.Stocks;

/// <summary>Measures a share against the index from its weekly returns, or says why it cannot be measured.</summary>
public static class StockStatistics
{
    /// <summary>Two years. Less says little about a share.</summary>
    public const int MinWeeks = 104;

    private const int DaysOfMinWeeks = MinWeeks * 7;

    /// <summary>In fewer sessions than this a new price appeared.</summary>
    private const double MinFreshSessions = 0.6;
    private const int LongestSilenceInDays = 30;

    /// <summary>The exchange stops a share at 20% a day. Opening after a stop may pass it upwards, a fall this deep in days is a split.</summary>
    private const double DeepestFall = -0.25;
    private const double HighestRise = 0.40;
    private const int DaysOfOneMove = 7;

    /// <param name="prices">Closes inside the window, oldest first.</param>
    /// <param name="index">Closes of the index by day, over the same window.</param>
    public static StockMeasure Measure(string ticker, decimal price, IReadOnlyList<(DateOnly Day, double Price)> prices, IReadOnlyDictionary<DateOnly, double> index)
    {
        if (prices.Count == 0 || index.Count == 0) return new(null, StockRefusal.NoHistory);
        var end = index.Keys.Max();
        if (end.DayNumber - prices[0].Day.DayNumber < DaysOfMinWeeks) return new(null, StockRefusal.ShortHistory);
        if (IsThin(prices, index, end)) return new(null, StockRefusal.ThinTrading);
        if (HasBreak(prices)) return new(null, StockRefusal.BrokenHistory);

        var weeks = WeeklyReturns.Pair(prices, index);
        return weeks.Count < MinWeeks ? new(null, StockRefusal.ThinTrading) : new(Fit(ticker, price, weeks), null);
    }

    /// <summary>A move between two sessions that no trading allows, so one of the prices is wrong or not corrected.</summary>
    public static bool HasBreak(IReadOnlyList<(DateOnly Day, double Price)> prices) => prices.Zip(prices.Skip(1)).Any(x => IsBreak(x.First, x.Second));

    /// <summary>Sample variance, a year of it.</summary>
    public static double YearlyVariance(IReadOnlyCollection<double> weekly)
    {
        if (weekly.Count < 2) return 0;
        var mean = weekly.Average();
        return weekly.Sum(x => Square(x - mean)) / (weekly.Count - 1) * WeeklyReturns.PerYear;
    }

    private static StockFit Fit(string ticker, decimal price, List<WeeklyPair> weeks)
    {
        var count = weeks.Count;
        var (own, market) = (weeks.Average(x => x.Own), weeks.Average(x => x.Market));
        var spread = weeks.Sum(x => Square(x.Market - market));
        var beta = spread > 0 ? weeks.Sum(x => (x.Own - own) * (x.Market - market)) / spread : 0;
        var alpha = own - beta * market;
        var residual = Math.Max(1e-12, weeks.Sum(x => Square(x.Own - alpha - beta * x.Market)) / (count - 2));
        var error = Math.Sqrt(residual * (1d / count + (spread > 0 ? market * market / spread : 0)));
        return new(ticker, price, alpha * WeeklyReturns.PerYear, error * WeeklyReturns.PerYear, beta, residual * WeeklyReturns.PerYear, YearlyVariance([.. weeks.Select(x => x.Own)]), weeks);
    }

    private static bool IsThin(IReadOnlyList<(DateOnly Day, double Price)> prices, IReadOnlyDictionary<DateOnly, double> index, DateOnly end)
    {
        var sessions = index.Keys.Count(x => x > prices[0].Day);
        var moves = prices.Zip(prices.Skip(1)).ToList();
        return moves.Count(x => x.Second.Price != x.First.Price) < sessions * MinFreshSessions
            || moves.Any(x => x.Second.Day.DayNumber - x.First.Day.DayNumber > LongestSilenceInDays)
            || end.DayNumber - prices[^1].Day.DayNumber > LongestSilenceInDays;
    }

    private static bool IsBreak((DateOnly Day, double Price) before, (DateOnly Day, double Price) now) =>
        now.Day.DayNumber - before.Day.DayNumber <= DaysOfOneMove && now.Price / before.Price - 1 is < DeepestFall or > HighestRise;

    private static double Square(double value) => value * value;
}
