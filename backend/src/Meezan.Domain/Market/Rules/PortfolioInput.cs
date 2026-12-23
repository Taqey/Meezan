namespace Meezan.Domain.Market.Rules;

public sealed record PortfolioInput(IReadOnlyList<StockRisk> Stocks, double MarketVariance, double RiskFree, decimal Amount, double CapPercent);
