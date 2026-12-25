using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Portfolio.Common.Models;

/// <param name="Stocks">The asked shares that can be measured, in the asked order.</param>
/// <param name="MarketVariance">Of EGX 30, for a year.</param>
/// <param name="Correlation">The average between the measured shares asked for.</param>
/// <param name="Refused">The asked shares that cannot be measured, and why.</param>
public sealed record PortfolioRisk(IReadOnlyList<StockRisk> Stocks, double MarketVariance, double Correlation, IReadOnlyDictionary<string, StockRefusal> Refused);
