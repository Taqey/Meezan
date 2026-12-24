using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>Writes a new price on a stock and everything computed from it.</summary>
public static class StockQuoteUpdate
{
    /// <summary>The exchange stops a share at 20% a day, so a bigger drop is probably a split and the older history needs adjusting.</summary>
    private const decimal LargestDrop = 0.25m;

    /// <summary>A sentence for the log when a person should look at it, otherwise null.</summary>
    public static string? Apply(Stock stock, SourceStockQuote quote, DateTime now)
    {
        var before = stock.Quote is null ? null : new { stock.Quote.Price, stock.Quote.ChangePct, stock.Quote.AsOf };
        stock.Quote ??= new StockQuote { Source = quote.Source };
        var isWholeSession = quote.High >= quote.Low && quote.Price <= quote.High && quote.Price >= quote.Low;
        (stock.Quote.Price, stock.Quote.AsOf, stock.Quote.Source) = (quote.Price, now, quote.Source);
        (stock.Quote.Open, stock.Quote.High, stock.Quote.Low) = isWholeSession ? (quote.Open, quote.High, quote.Low) : (quote.Open, null, null);

        // The same price and the same change on a later day means it did not trade today.
        var didNotTrade = before is not null && before.Price == quote.Price && before.ChangePct == Rounded(quote.ChangePct) && CairoTime.DayOf(before.AsOf) < CairoTime.DayOf(now);
        stock.Quote.ChangePct = didNotTrade ? 0 : Rounded(quote.ChangePct);
        stock.Quote.MarketCap = quote.MarketCap is >= 0 ? decimal.Round(quote.MarketCap.Value, 2) : stock.Quote.MarketCap;

        UseSourceRatios(stock, quote, now);
        StockNumbers.Revalue(stock, now);
        StockNumbers.UpdateLevels(stock);
        return before is not null && quote.Price < before.Price * (1 - LargestDrop) ? $"{stock.Ticker}: REVIEW, fell from {before.Price:0.####} to {quote.Price:0.####}, maybe a split." : null;
    }

    /// <summary>Only where we have no earnings or book value of our own to compute the ratio from.</summary>
    private static void UseSourceRatios(Stock stock, SourceStockQuote quote, DateTime now)
    {
        if (quote.Pe is null && quote.Pb is null) return;
        var numbers = stock.Fundamentals ??= new StockFundamentals { Source = quote.Source, AsOf = CairoTime.DayOf(now) };
        if (numbers.Eps is null) numbers.Pe = Fits(quote.Pe);
        if (numbers.Bvps is null) numbers.Pb = Fits(quote.Pb);
    }

    private static decimal? Fits(decimal? ratio) => ratio is > -9999 and < 9999 ? decimal.Round(ratio.Value, 4) : null;

    private static decimal? Rounded(decimal? change) => change is > -1000 and < 1000 ? decimal.Round(change.Value, 4) : null;
}
