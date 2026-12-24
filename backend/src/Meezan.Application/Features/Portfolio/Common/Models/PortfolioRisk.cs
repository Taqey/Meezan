using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Portfolio.Common.Models;

/// <param name="Stocks">Only those with a price and enough history.</param>
public sealed record PortfolioRisk(IReadOnlyList<StockRisk> Stocks, double MarketVariance);
