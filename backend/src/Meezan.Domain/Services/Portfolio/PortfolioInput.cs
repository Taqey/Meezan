using Meezan.Domain.Services.Stocks;

namespace Meezan.Domain.Services.Portfolio;

/// <param name="Correlation">Average correlation between the chosen shares.</param>
/// <param name="RiskFree">In the unit of the shares' returns.</param>
public sealed record PortfolioInput(IReadOnlyList<StockRisk> Stocks, double MarketVariance, double RiskFree, decimal Amount, double CapPercent, double Correlation = 0, PortfolioModel Model = PortfolioModel.SingleIndex);
