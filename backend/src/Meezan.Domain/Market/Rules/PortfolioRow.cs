namespace Meezan.Domain.Market.Rules;

public sealed record PortfolioRow(string Ticker, double Percent, int Shares, decimal Cost);
