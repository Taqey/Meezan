using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using Meezan.Application.Common.Interfaces.Integrations;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

/// <summary>
/// Scrapes TradingView's Egypt Scanner API (https://scanner.tradingview.com/egypt/scan)
/// for live EGX stock prices, daily % changes, market cap, P/E, and P/B in a single bulk request.
/// Falls back to <see cref="MubasherScraperClient"/> only when a ticker is missing from TradingView.
/// </summary>
public sealed class TradingViewScraperClient : IStockScraperClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TradingViewScraperClient> _logger;
    private readonly MubasherScraperClient _mubasherFallback;

    private const string ScannerUrl = "https://scanner.tradingview.com/egypt/scan";

    private static readonly ConcurrentDictionary<string, TvStockQuote> CachedQuotes = new(StringComparer.OrdinalIgnoreCase);
    private static DateTime _cacheTimestampUtc = DateTime.MinValue;
    private static readonly TimeSpan CacheValidity = TimeSpan.FromMinutes(2);
    private static readonly SemaphoreSlim CacheLock = new(1, 1);

    private static readonly Dictionary<string, string> TickerAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        { "EGS385S1C012", "FERC" },
        { "NDRL.", "NDRL" },
        { "KORA...", "KORA" },
        { "ACRO", "EGS3E071C013-EGP" },
        { "EKHO", "VLMR" },
        { "MKIT", "EGS659O1C015" },
        { "AR_EACالمصريهالعربيهثمارلتداول", "EASB" },
        { "AR_الاستثمارالعقاريالعربياليكو", "RREI" },
        { "AR_الاسكندريهللخدماتالطبيهالمر", "AMES" },
        { "AR_الحديدوالصلبالمصريه", "IRON" },
        { "AR_العامهلصناعهالورقراكتا", "RAKT" },
        { "AR_العربيهوبولفاراللغزلوالنسيج", "APSW" },
        { "AR_المجموعهالمصريهالعقاريه", "AREH" },
        { "AR_تايكونانفستمنتسهولدنج", "TYCN" },
        { "AR_روادالسياحهالرواد", "ROTO" },
        { "AR_سبيدميديكال", "SPMD" },
        { "AR_شمالالصعيدللتنميهوالانتاجال", "NEDA" },
        { "AR_كرستماركللمقاولاتوالتطويرال", "CRST" },
        { "AR_مجموعهجيامسيللاستثماراتالصن", "GMCI" }
    };

    public sealed record TvStockQuote(
        string Ticker,
        decimal? Close,
        decimal? ChangePct,
        decimal? MarketCap,
        string? Currency,
        decimal? PeRatio,
        decimal? PbRatio,
        decimal? Open = null,
        decimal? High = null,
        decimal? Low = null
    );

    public TradingViewScraperClient(
        HttpClient httpClient,
        ILogger<TradingViewScraperClient> logger,
        MubasherScraperClient mubasherFallback)
    {
        _httpClient = httpClient;
        _logger = logger;
        _mubasherFallback = mubasherFallback;
    }

    public async Task<ScrapedMarketData?> ScrapeMarketDataAsync(string ticker, CancellationToken ct = default)
    {
        await EnsureQuotesLoadedAsync(ct);

        if (!TryGetQuote(ticker, out var quote) || quote.Close is null)
        {
            _logger.LogInformation("TradingView: {Ticker} missing or has no close; falling back to Mubasher.", ticker);
            return await _mubasherFallback.ScrapeMarketDataAsync(ticker, ct);
        }

        return new ScrapedMarketData(
            Ticker: ticker,
            NominalValue: null,
            MarketValue: quote.MarketCap,
            BookValue: null,
            PbRatio: quote.PbRatio,
            Eps: null,
            PeRatio: quote.PeRatio,
            SharesOutstanding: null,
            Currency: quote.Currency ?? "EGP",
            High: quote.High,
            Low: quote.Low,
            Open: quote.Open,
            ClosingPrice: quote.Close,
            SourceLastUpdateText: "TradingView",
            IsNotFound: false
        );
    }

    public async Task<ScrapedSupportResistance?> ScrapeSupportResistanceAsync(string ticker, CancellationToken ct = default)
    {
        await EnsureQuotesLoadedAsync(ct);

        if (!TryGetQuote(ticker, out var quote) || quote.Close is null)
        {
            return await _mubasherFallback.ScrapeSupportResistanceAsync(ticker, ct);
        }

        var sr = ComputeNextSessionPivot(quote.High, quote.Low, quote.Close);
        return new ScrapedSupportResistance(
            Ticker: ticker,
            LastPrice: quote.Close,
            ChangePct: quote.ChangePct,
            Pivot: sr?.Pivot,
            R1: sr?.R1,
            R2: sr?.R2,
            S1: sr?.S1,
            S2: sr?.S2
        );
    }

    /// <summary>
    /// Computes next-session Classic Pivot Points (Pivot, R1, R2, S1, S2) from today's H/L/C.
    /// </summary>
    public static (decimal Pivot, decimal R1, decimal R2, decimal S1, decimal S2)? ComputeNextSessionPivot(
        decimal? high,
        decimal? low,
        decimal? close)
    {
        if (high is null || low is null || close is null) return null;
        if (high <= 0m || low <= 0m || close <= 0m || high < low) return null;

        var h = high.Value;
        var l = low.Value;
        var c = close.Value;
        var pivot = (h + l + c) / 3m;
        var r1 = 2m * pivot - l;
        var s1 = Math.Max(0.01m, 2m * pivot - h);
        var r2 = pivot + (h - l);
        var s2 = Math.Max(0.01m, pivot - (h - l));

        return (
            Math.Round(pivot, 2, MidpointRounding.AwayFromZero),
            Math.Round(r1, 2, MidpointRounding.AwayFromZero),
            Math.Round(r2, 2, MidpointRounding.AwayFromZero),
            Math.Round(s1, 2, MidpointRounding.AwayFromZero),
            Math.Round(s2, 2, MidpointRounding.AwayFromZero)
        );
    }

    private static bool TryGetQuote(string ticker, out TvStockQuote quote)
    {
        if (CachedQuotes.TryGetValue(ticker, out quote!)) return true;
        if (TickerAliases.TryGetValue(ticker, out var alias) && CachedQuotes.TryGetValue(alias, out quote!))
            return true;
        var trimmed = ticker.TrimEnd('.');
        if (!string.Equals(trimmed, ticker, StringComparison.Ordinal) &&
            CachedQuotes.TryGetValue(trimmed, out quote!))
            return true;
        return false;
    }

    private async Task EnsureQuotesLoadedAsync(CancellationToken ct)
    {
        if (DateTime.UtcNow - _cacheTimestampUtc < CacheValidity && !CachedQuotes.IsEmpty)
            return;

        await CacheLock.WaitAsync(ct);
        try
        {
            if (DateTime.UtcNow - _cacheTimestampUtc < CacheValidity && !CachedQuotes.IsEmpty)
                return;

            var payload = JsonSerializer.Serialize(new
            {
                filter = new[] { new { left = "exchange", operation = "equal", right = "EGX" } },
                options = new { lang = "en" },
                columns = new[] { "name", "close", "change", "market_cap_basic", "currency", "price_earnings_ttm", "price_book_fq", "open", "high", "low" },
                range = new[] { 0, 350 }
            });

            using var req = new HttpRequestMessage(HttpMethod.Post, ScannerUrl)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };
            req.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0");

            using var resp = await _httpClient.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("TradingView scanner returned HTTP {Status}.", (int)resp.StatusCode);
                return;
            }

            var json = await resp.Content.ReadAsStringAsync(ct);
            var parsed = ParseScannerResponse(json);
            if (parsed.Count > 0)
            {
                CachedQuotes.Clear();
                foreach (var q in parsed)
                    CachedQuotes[q.Ticker] = q;
                _cacheTimestampUtc = DateTime.UtcNow;
                _logger.LogInformation("TradingView: loaded {Count} EGX stock quotes.", parsed.Count);
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "TradingView scanner request failed.");
        }
        finally
        {
            CacheLock.Release();
        }
    }

    public static List<TvStockQuote> ParseScannerResponse(string json)
    {
        var list = new List<TvStockQuote>();
        if (string.IsNullOrWhiteSpace(json)) return list;

        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("data", out var dataEl) ||
            dataEl.ValueKind != JsonValueKind.Array)
            return list;

        foreach (var row in dataEl.EnumerateArray())
        {
            if (!row.TryGetProperty("d", out var dEl) ||
                dEl.ValueKind != JsonValueKind.Array ||
                dEl.GetArrayLength() < 4)
                continue;

            var ticker = dEl[0].GetString()?.Trim();
            if (string.IsNullOrWhiteSpace(ticker)) continue;

            decimal? close = ReadNullableDecimal(dEl[1]);
            decimal? change = ReadNullableDecimal(dEl[2]);
            decimal? marketCap = ReadNullableDecimal(dEl[3]);
            string? currency = dEl.GetArrayLength() > 4 && dEl[4].ValueKind == JsonValueKind.String
                ? dEl[4].GetString()
                : "EGP";
            decimal? pe = dEl.GetArrayLength() > 5 ? ReadNullableDecimal(dEl[5]) : null;
            decimal? pb = dEl.GetArrayLength() > 6 ? ReadNullableDecimal(dEl[6]) : null;
            decimal? open = dEl.GetArrayLength() > 7 ? ReadNullableDecimal(dEl[7]) : null;
            decimal? high = dEl.GetArrayLength() > 8 ? ReadNullableDecimal(dEl[8]) : null;
            decimal? low = dEl.GetArrayLength() > 9 ? ReadNullableDecimal(dEl[9]) : null;

            list.Add(new TvStockQuote(ticker.ToUpperInvariant(), close, change, marketCap, currency, pe, pb, open, high, low));
        }

        return list;
    }

    private static decimal? ReadNullableDecimal(JsonElement el) =>
        el.ValueKind == JsonValueKind.Number && el.TryGetDecimal(out var v) ? v : null;
}
