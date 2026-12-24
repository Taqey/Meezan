using Meezan.Infrastructure.Integrations.Scraping.Clients;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Meezan.Infrastructure.AdminV1.Sources;

/// <summary>The Egypt scanner: every share, or the named indices, in one request. The existing parser reads the answer.</summary>
internal sealed class TradingViewScanner(HttpClient http, ILogger<TradingViewScanner> logger)
{
    private const string Url = "https://scanner.tradingview.com/egypt/scan";
    private const int MostRows = 400;
    private static readonly string[] Columns = ["name", "close", "change", "market_cap_basic", "currency", "price_earnings_ttm", "price_book_fq", "open", "high", "low"];

    public Task<IReadOnlyList<TvStockQuote>> GetSharesAsync(CancellationToken cancellationToken) =>
        ScanAsync(new { filter = new[] { new { left = "exchange", operation = "equal", right = "EGX" } }, options = new { lang = "en" }, columns = Columns, range = new[] { 0, MostRows } }, cancellationToken);

    public Task<IReadOnlyList<TvStockQuote>> GetSymbolsAsync(IEnumerable<string> symbols, CancellationToken cancellationToken) =>
        ScanAsync(new { symbols = new { tickers = symbols.ToArray() }, columns = Columns }, cancellationToken);

    private async Task<IReadOnlyList<TvStockQuote>> ScanAsync(object query, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.PostAsJsonAsync(Url, query, cancellationToken);
            response.EnsureSuccessStatusCode();
            return TradingViewScraperClient.ParseScannerResponse(await response.Content.ReadAsStringAsync(cancellationToken));
        }
        catch (Exception exception) when (exception is HttpRequestException or System.Text.Json.JsonException or InvalidOperationException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("The TradingView scanner gave nothing ({Error}).", exception.GetType().Name);
            return [];
        }
    }
}
