using Meezan.Infrastructure.DataSources.Catalog;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;

/// <summary>The Egypt scanner: every share, or the named indices, in one request. The existing parser reads the answer.</summary>
internal sealed class MarketScanClient(HttpClient http, ILogger<MarketScanClient> logger)
{
    private const int MostRows = 400;
    private static readonly string[] Columns =
    [
        "name", "close", "change", "market_cap_basic", "currency", "price_earnings_ttm", "price_book_fq", "open", "high", "low",
        "dividend_amount_recent", "dividend_ex_date_recent", "dividend_payment_date_recent", "dividend_amount_upcoming", "dividend_ex_date_upcoming", "dividend_payment_date_upcoming"
    ];

    public Task<IReadOnlyList<MarketScanRow>> GetSharesAsync(CancellationToken cancellationToken) =>
        ScanAsync(new { filter = new[] { new { left = "exchange", operation = "equal", right = "EGX" } }, options = new { lang = "en" }, columns = Columns, range = new[] { 0, MostRows } }, cancellationToken);

    public Task<IReadOnlyList<MarketScanRow>> GetSymbolsAsync(IEnumerable<string> symbols, CancellationToken cancellationToken) =>
        ScanAsync(new { symbols = new { tickers = symbols.ToArray() }, columns = Columns }, cancellationToken);

    private async Task<IReadOnlyList<MarketScanRow>> ScanAsync(object query, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.PostAsJsonAsync(MarketScanProvider.Url, query, cancellationToken);
            response.EnsureSuccessStatusCode();
            return MarketScanParser.ParseScannerResponse(await response.Content.ReadAsStringAsync(cancellationToken));
        }
        catch (Exception exception) when (exception is HttpRequestException or System.Text.Json.JsonException or InvalidOperationException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("The market scan gave nothing ({Error}).", exception.GetType().Name);
            return [];
        }
    }
}
