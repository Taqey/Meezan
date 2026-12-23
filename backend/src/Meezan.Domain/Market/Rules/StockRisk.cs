namespace Meezan.Domain.Market.Rules;

/// <summary>Yearly numbers as fractions, from the single-index model.</summary>
public sealed record StockRisk(string Ticker, decimal Price, double ExpectedReturn, double Volatility, double Beta, double ResidualVariance);
