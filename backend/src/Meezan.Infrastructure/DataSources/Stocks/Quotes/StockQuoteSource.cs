using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Stocks.Page;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Table;

namespace Meezan.Infrastructure.DataSources.Stocks.Quotes;

/// <summary>The market scan first, for all at once; then the companies table for all if the scan is down; then the page of the few that are still missing.</summary>
internal sealed class StockQuoteSource(MarketScanClient scanner, StockQuoteTableSource table, StockPageClient pages, SourcePace pace) : IStockQuoteSource
{
    private const int MostPages = 40;

    public async Task<IReadOnlyList<SourceStockQuote>> GetAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default)
    {
        var rows = (await scanner.GetSharesAsync(cancellationToken)).DistinctBy(x => x.Ticker).ToDictionary(x => x.Ticker, StringComparer.OrdinalIgnoreCase);
        var found = tickers.Select(ticker => FromScanner(ticker, rows)).OfType<SourceStockQuote>().ToList();
        if (rows.Count == 0) found.AddRange(await table.GetAsync(tickers, cancellationToken));

        foreach (var ticker in tickers.Except(found.Select(x => x.Ticker), StringComparer.OrdinalIgnoreCase).Take(MostPages).ToList())
        {
            await Task.Delay(pace.BetweenPages, cancellationToken);
            if (await FromPageAsync(ticker, cancellationToken) is { } quote) found.Add(quote);
        }

        return found;
    }

    private static SourceStockQuote? FromScanner(string ticker, Dictionary<string, MarketScanRow> rows)
    {
        var row = rows.GetValueOrDefault(ticker) ?? rows.GetValueOrDefault(TickerAliases.MarketScan.GetValueOrDefault(ticker, ticker));
        return row?.Close is > 0 and var price ? new(ticker, price, row.ChangePct, row.Open, row.High, row.Low, row.MarketCap, row.PeRatio, row.PbRatio, MarketScanProvider.Name, row.Dividends) : null;
    }

    private async Task<SourceStockQuote?> FromPageAsync(string ticker, CancellationToken cancellationToken)
    {
        var page = await pages.GetAsync(ticker, cancellationToken);
        return page?.ClosingPrice is > 0 and var price ? new(ticker, price, null, page.Open, page.High, page.Low, page.MarketValue, null, null, StockPagesProvider.Name) : null;
    }
}
