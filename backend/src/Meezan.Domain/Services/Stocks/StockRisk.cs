namespace Meezan.Domain.Services.Stocks;

/// <summary>Yearly numbers as fractions, from the single-index model.</summary>
public sealed record StockRisk(string Ticker, decimal Price, double ExpectedReturn, double Volatility, double Beta, double ResidualVariance);
