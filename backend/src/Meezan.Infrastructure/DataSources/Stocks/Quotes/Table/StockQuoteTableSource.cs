using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Application.Features.DataSources.Common.Models;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.DataSources.Stocks.Quotes.Table;

/// <summary>The companies table: price and change only.</summary>
internal sealed class StockQuoteTableSource(HttpClient http, ILogger<StockQuoteTableSource> logger)
{
    public async Task<IReadOnlyList<SourceStockQuote>> GetAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken)
    {
        try
        {
            var companies = await StockQuoteTableParser.ParseAsync(await http.GetStringAsync(DataProviders.StockTable.Url, cancellationToken), cancellationToken);
            var rows = companies.Where(x => x is { Price: > 0, IsStale: false }).DistinctBy(x => x.Symbol).ToDictionary(x => x.Symbol, StringComparer.OrdinalIgnoreCase);
            return [.. from ticker in tickers
                       let row = rows.GetValueOrDefault(ticker) ?? rows.GetValueOrDefault(TickerAliases.StockTable.GetValueOrDefault(ticker, ticker))
                       where row is not null
                       select new SourceStockQuote(ticker, row.Price!.Value, row.ChangePct, null, null, null, null, null, null, DataProviders.StockTable.Name)];
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("The companies table gave nothing ({Error}).", exception.GetType().Name);
            return [];
        }
    }
}
