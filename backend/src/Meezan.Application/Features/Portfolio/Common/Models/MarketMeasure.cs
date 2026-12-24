using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Portfolio.Common.Models;

/// <summary>Every share against EGX 30, kept together because the estimates lean on all of them.</summary>
/// <param name="Weeks">Weekly returns of the measured shares.</param>
public sealed record MarketMeasure(double MarketVariance, IReadOnlyDictionary<string, StockRisk> Stocks, IReadOnlyDictionary<string, IReadOnlyList<WeeklyPair>> Weeks, IReadOnlyDictionary<string, StockRefusal> Refused);
