namespace Meezan.Domain.Services.Stocks;

/// <summary>The regression of a share on the index: own return = alpha + beta × index return + the rest. Yearly fractions, weekly figures × 52.</summary>
/// <param name="AlphaError">The standard error of alpha: how far off it may be by chance.</param>
public sealed record StockFit(string Ticker, decimal Price, double Alpha, double AlphaError, double Beta, double ResidualVariance, double Variance, IReadOnlyList<WeeklyPair> Weeks);
