using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Scraping.Services;

public sealed record RawStockScrape(
    Stock Stock,
    StockMarketData? MarketData,
    StockSupportResistance? SupportResistance,
    bool IsNotFound = false,
    bool IsStale = false);
