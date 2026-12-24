using Meezan.Domain.Services.Stocks;

namespace Meezan.Domain.Services.Portfolio;

public sealed record PortfolioInput(IReadOnlyList<StockRisk> Stocks, double MarketVariance, double RiskFree, decimal Amount, double CapPercent);
