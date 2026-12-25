namespace Meezan.Domain.Services.Stocks;

/// <summary>Yearly numbers as fractions, weekly figures × 52.</summary>
/// <param name="Beta">How much it moves when the index moves by one.</param>
/// <param name="ResidualVariance">Its own movement, which the index does not explain.</param>
public sealed record StockRisk(string Ticker, decimal Price, double ExpectedReturn, double Volatility, double Beta, double ResidualVariance);
