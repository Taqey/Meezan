namespace Meezan.Domain.Services.Stocks;

/// <summary>
/// What each share is expected to return in a year. Three years of history say little about the average: a share that gained 130% a year mostly had luck.
/// So the part of its return the market does not explain (alpha) is pulled towards zero, the more so the less certain it is (Vasicek, James and Stein).
/// </summary>
public static class ExpectedReturns
{
    /// <summary>More than this in a year is a payment that does not repeat.</summary>
    private const double MostCash = 0.15;

    /// <param name="fits">All measured shares, not only the chosen ones: together they show how much of alpha is real.</param>
    /// <param name="marketReturn">Yearly return of the index in the window.</param>
    /// <param name="cashYield">Cash dividends of the last twelve months ÷ price. The closes do not contain them.</param>
    public static List<StockRisk> Estimate(IReadOnlyCollection<StockFit> fits, double marketReturn, IReadOnlyDictionary<string, double> cashYield)
    {
        var real = RealSpread(fits);
        return [.. fits.Select(x => new StockRisk(x.Ticker, x.Price, Trust(x, real) * x.Alpha + x.Beta * marketReturn + Math.Min(MostCash, cashYield.GetValueOrDefault(x.Ticker)), Math.Sqrt(x.Variance), x.Beta, x.ResidualVariance))];
    }

    /// <summary>The variance of true alphas: what is seen, less what chance alone would show.</summary>
    private static double RealSpread(IReadOnlyCollection<StockFit> fits) =>
        fits.Count == 0 ? 0 : Math.Max(0, fits.Average(x => x.Alpha * x.Alpha - x.AlphaError * x.AlphaError));

    private static double Trust(StockFit fit, double real) => real > 0 ? real / (real + fit.AlphaError * fit.AlphaError) : 0;
}
