namespace Meezan.Domain.Services.Portfolio;

public sealed record PortfolioRow(string Ticker, double Percent, int Shares, decimal Cost);
