using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Services.Market;
using Meezan.Application.Features.Scraping.Services;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Scraping.Commands.RunCombinedScrape.Helpers;

public static class StockRawScrapeExecutor
{
    public static async Task<RawStockScrape> ScrapeRawAsync(
        IStockScraperClient scraperClient,
        Stock stock,
        ScrapeDataBucket bucket,
        CancellationToken ct)
    {
        StockMarketData? mdEntity = null;
        StockSupportResistance? srEntity = null;

        var md = await scraperClient.ScrapeMarketDataAsync(stock.Ticker, ct);
        bool isNotFound = md?.IsNotFound == true;
        bool isStale = false;

        if (md is not null && !isNotFound)
        {
            var isNonMubasherSource =
                string.Equals(md.SourceLastUpdateText, "TradingView", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(md.SourceLastUpdateText, "Starta", StringComparison.OrdinalIgnoreCase);

            var updateText = isNonMubasherSource
                ? null
                : (stock.MarketData?.SourceLastUpdateText ?? md.SourceLastUpdateText);

            if (!string.IsNullOrWhiteSpace(updateText) && MubasherStaleDetector.IsStale(updateText))
            {
                isStale = true;
            }

            var fetchedAt = DateTime.UtcNow;
            if (bucket == ScrapeDataBucket.LiveDaily)
            {
                var existing = stock.MarketData;
                var closingPrice = md.ClosingPrice;
                var shares = existing?.SharesOutstanding;
                decimal? marketVal = (closingPrice.HasValue && shares.HasValue && shares.Value > 0)
                    ? closingPrice.Value * shares.Value
                    : existing?.MarketValue;

                mdEntity = new StockMarketData
                {
                    StockId = stock.Id,
                    NominalValue = existing?.NominalValue,
                    MarketValue = marketVal,
                    BookValue = existing?.BookValue,
                    PbRatio = existing?.PbRatio,
                    Eps = existing?.Eps,
                    PeRatio = existing?.PeRatio,
                    SharesOutstanding = shares,
                    EarningsGrowthRate = existing?.EarningsGrowthRate,
                    EpsGrowthRate = existing?.EpsGrowthRate,
                    FreeCashFlow = existing?.FreeCashFlow,
                    Currency = existing?.Currency,
                    High = md.High,
                    Low = md.Low,
                    Open = md.Open,
                    ClosingPrice = closingPrice,
                    SourceLastUpdateText = md.SourceLastUpdateText,
                    FetchedAt = fetchedAt,
                    SlowDataFetchedAt = existing?.SlowDataFetchedAt
                };
            }
            else
            {
                var latestClose = stock.MarketData?.ClosingPrice;
                var peRatio = StockScrapeValuationResolver.CalculateRatio(latestClose, md.Eps);
                var pbRatio = StockScrapeValuationResolver.CalculateRatio(latestClose, md.BookValue);
                var shares = md.SharesOutstanding ?? stock.MarketData?.SharesOutstanding;
                decimal? marketVal = (latestClose.HasValue && shares.HasValue && shares.Value > 0)
                    ? latestClose.Value * shares.Value
                    : (md.MarketValue ?? stock.MarketData?.MarketValue);

                mdEntity = new StockMarketData
                {
                    StockId = stock.Id,
                    NominalValue = md.NominalValue,
                    MarketValue = marketVal,
                    BookValue = md.BookValue,
                    PbRatio = pbRatio,
                    Eps = md.Eps,
                    PeRatio = peRatio,
                    SharesOutstanding = shares,
                    EarningsGrowthRate = stock.MarketData?.EarningsGrowthRate,
                    EpsGrowthRate = stock.MarketData?.EpsGrowthRate,
                    FreeCashFlow = stock.MarketData?.FreeCashFlow,
                    Currency = md.Currency,
                    High = stock.MarketData?.High,
                    Low = stock.MarketData?.Low,
                    Open = stock.MarketData?.Open,
                    ClosingPrice = latestClose,
                    SourceLastUpdateText = stock.MarketData?.SourceLastUpdateText,
                    FetchedAt = stock.MarketData?.FetchedAt ?? fetchedAt,
                    SlowDataFetchedAt = fetchedAt
                };
            }
        }

        if (bucket == ScrapeDataBucket.LiveDaily)
        {
            var sr = await scraperClient.ScrapeSupportResistanceAsync(stock.Ticker, ct);
            if (sr is not null)
            {
                var changePct = sr.ChangePct;

                // Rule: If price and changePct are unchanged from the previous session (prior day),
                // the stock did not trade in the current session; set its daily change to 0%.
                // (Note: Guarded by FetchedAt < today so multiple scrape runs on the same day don't overwrite valid daily changes with 0).
                var isPreviousDayData = stock.MarketData?.FetchedAt.Date < DateTime.UtcNow.Date;
                if (isPreviousDayData &&
                    stock.MarketData?.ClosingPrice != null &&
                    mdEntity?.ClosingPrice != null &&
                    stock.MarketData.ClosingPrice == mdEntity.ClosingPrice &&
                    stock.SupportResistance?.ChangePct != null &&
                    stock.SupportResistance.ChangePct == changePct)
                {
                    changePct = 0m;
                }

                srEntity = new StockSupportResistance
                {
                    StockId = stock.Id,
                    LastPrice = sr.LastPrice,
                    ChangePct = changePct,
                    Pivot = sr.Pivot,
                    R1 = sr.R1,
                    R2 = sr.R2,
                    S1 = sr.S1,
                    S2 = sr.S2,
                    FetchedAt = DateTime.UtcNow
                };
            }
        }

        return new RawStockScrape(stock, mdEntity, srEntity, isNotFound, isStale);
    }
}
