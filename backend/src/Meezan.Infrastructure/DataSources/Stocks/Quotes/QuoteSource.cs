using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Stocks.Page;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Table;

namespace Meezan.Infrastructure.DataSources.Stocks.Quotes;

/// <summary>TradingView first, for all at once; then Starta for all if TradingView is down; then the Mubasher page of the few that are still missing.</summary>
internal sealed class QuoteSource(TradingViewScanner scanner, StartaPrices starta, MubasherScraperClient mubasher, SourcePace pace) : IQuoteSource
{
    private const int MostPages = 40;

    public async Task<IReadOnlyList<SourceQuote>> GetAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default)
    {
        var rows = (await scanner.GetSharesAsync(cancellationToken)).DistinctBy(x => x.Ticker).ToDictionary(x => x.Ticker, StringComparer.OrdinalIgnoreCase);
        var found = tickers.Select(ticker => FromScanner(ticker, rows)).OfType<SourceQuote>().ToList();
        if (rows.Count == 0) found.AddRange(await starta.GetAsync(tickers, cancellationToken));

        foreach (var ticker in tickers.Except(found.Select(x => x.Ticker), StringComparer.OrdinalIgnoreCase).Take(MostPages).ToList())
        {
            await Task.Delay(pace.BetweenPages, cancellationToken);
            if (await FromPageAsync(ticker, cancellationToken) is { } quote) found.Add(quote);
        }

        return found;
    }

    private static SourceQuote? FromScanner(string ticker, Dictionary<string, TvStockQuote> rows)
    {
        var row = rows.GetValueOrDefault(ticker) ?? rows.GetValueOrDefault(TickerAliases.TradingView.GetValueOrDefault(ticker, ticker));
        return row?.Close is > 0 and var price ? new(ticker, price, row.ChangePct, row.Open, row.High, row.Low, row.MarketCap, row.PeRatio, row.PbRatio, "TradingView") : null;
    }

    private async Task<SourceQuote?> FromPageAsync(string ticker, CancellationToken cancellationToken)
    {
        var page = await mubasher.ScrapeMarketDataAsync(ticker, cancellationToken);
        return page?.ClosingPrice is > 0 and var price ? new(ticker, price, null, page.Open, page.High, page.Low, page.MarketValue, null, null, "Mubasher") : null;
    }
}
