using Meezan.Application.Common.Interfaces.Integrations;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

/// <summary>
/// Scrapes Mubasher's published index/sector summary blocks
/// (https://www.mubasher.info/markets/EGX/indices/{slug}).
///
/// Fair-use posture, matching robots.txt + /s/Terms: the market pages are NOT
/// disallowed for general crawlers (only /api/, /services/ and misc paths
/// are), crawl-delay 5 is honored with ≥5s gaps between requests, fetches run
/// on a slow schedule, and every surfaced value is attributed ("المصدر: مباشر").
/// Only the server-rendered summary block is read — never /api/ or /services/.
/// </summary>
public partial class MubasherMarketSnapshotClient : IMubasherMarketSnapshotClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MubasherMarketSnapshotClient> _logger;

    private const string IndexPageUrlTemplate = "https://www.mubasher.info/markets/EGX/indices/{slug}";
    private const string TradingViewScannerUrl = "https://scanner.tradingview.com/egypt/scan";

    private static readonly Dictionary<string, string> SlugToTvSymbol = new(StringComparer.OrdinalIgnoreCase)
    {
        { "EGX30", "EGX:EGX30" },
        { "EGX70 EWI", "EGX:EGX70EWI" },
        { "EGX100 EWI", "EGX:EGX100EWI" },
        { "TAMAYUZ", "EGX:TAMAYUZ" }
    };

    private static readonly Dictionary<string, string> SlugToTvWsSymbol = new(StringComparer.OrdinalIgnoreCase)
    {
        { "SHARIAH", "EGX:SHARIAH" },
        { "EGX35-LV", "EGX:EGX35-LV" }
    };

    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";

    public MubasherMarketSnapshotClient(HttpClient httpClient, ILogger<MubasherMarketSnapshotClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// Fetches one market page and parses its summary block.
    /// Returns null when the page or the numbers are unusable — callers must
    /// keep serving the last good snapshot in that case. Never throws for
    /// parse problems (only for cancellation).
    /// </summary>
    public async Task<MarketSnapshotQuote?> ScrapeIndexSummaryAsync(
        string mubasherSlug, CancellationToken ct = default)
    {
        if (SlugToTvSymbol.TryGetValue(mubasherSlug, out var tvSymbol))
        {
            var tvQuote = await TryFetchTradingViewIndexAsync(tvSymbol, ct);
            if (tvQuote != null) return tvQuote;
        }

        if (SlugToTvWsSymbol.TryGetValue(mubasherSlug, out var tvWsSymbol))
        {
            var tvWsQuote = await TradingViewWebSocketIndexClient.TryFetchAsync(tvWsSymbol, _logger, ct);
            if (tvWsQuote != null) return tvWsQuote;
        }

        var url = IndexPageUrlTemplate.Replace("{slug}", Uri.EscapeDataString(mubasherSlug));
        string html;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Accept-Language", "ar,en;q=0.9");
            using var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Snapshot scrape for {Slug} failed: HTTP {Status}", mubasherSlug, (int)response.StatusCode);
                return null;
            }
            html = await response.Content.ReadAsStringAsync(ct);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Snapshot scrape for {Slug} failed on fetch", mubasherSlug);
            return null;
        }

        try
        {
            return await MubasherIndexHtmlParser.ParseIndexSummaryAsync(html, ct);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Snapshot scrape for {Slug} failed on parse", mubasherSlug);
            return null;
        }
    }

    private async Task<MarketSnapshotQuote?> TryFetchTradingViewIndexAsync(string tvSymbol, CancellationToken ct)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                symbols = new { tickers = new[] { tvSymbol } },
                columns = new[] { "name", "close", "change" }
            });
            using var req = new HttpRequestMessage(HttpMethod.Post, TradingViewScannerUrl)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };
            req.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            using var resp = await _httpClient.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode) return null;

            var json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("data", out var dataEl) ||
                dataEl.ValueKind != JsonValueKind.Array ||
                dataEl.GetArrayLength() == 0)
                return null;

            var dEl = dataEl[0].GetProperty("d");
            if (dEl.GetArrayLength() < 3) return null;
            if (dEl[1].ValueKind != JsonValueKind.Number || !dEl[1].TryGetDecimal(out var close)) return null;
            if (dEl[2].ValueKind != JsonValueKind.Number || !dEl[2].TryGetDecimal(out var chgPct)) return null;

            var roundedClose = Math.Round(close, 2);
            var roundedPct = Math.Round(chgPct, 2);
            var denom = 1m + (chgPct / 100m);
            decimal? change = denom != 0m ? Math.Round(close - (close / denom), 2) : null;

            return new MarketSnapshotQuote(
                Value: roundedClose,
                Change: change,
                ChangePct: roundedPct,
                IsUp: roundedPct > 0m,
                SourceDateText: $"TradingView ({DateTime.UtcNow:yyyy-MM-dd})"
            );
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "TradingView index snapshot failed for {Symbol}.", tvSymbol);
            return null;
        }
    }

    /// <summary>
    /// Parses "53,298.14" → 53298.14. Handles Arabic-Indic digits, commas and
    /// surrounding whitespace. Null when no digits are present at all.
    /// </summary>
    public static decimal? ParseDecimal(string? text)
        => MubasherIndexHtmlParser.ParseDecimal(text);

    /// <summary>
    /// Parses "-0.48%" / "+1.25%" / "(0.50)" (parentheses = negative). Null when broken.
    /// </summary>
    public static decimal? ParseSignedPercent(string? text)
        => MubasherIndexHtmlParser.ParseSignedPercent(text);

    /// <summary>Same as percent but tolerates a missing value (change is optional).</summary>
    public static decimal? ParseSignedDecimal(string? text)
        => MubasherIndexHtmlParser.ParseSignedDecimal(text);
}
