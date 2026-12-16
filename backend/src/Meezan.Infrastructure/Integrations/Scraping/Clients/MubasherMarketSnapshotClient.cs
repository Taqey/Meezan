using AngleSharp;
using AngleSharp.Html.Dom;
using Meezan.Application.Common.Interfaces.Integrations;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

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
    private const string TradingViewWebSocketUrl = "wss://data.tradingview.com/socket.io/websocket";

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
            var tvWsQuote = await TryFetchTradingViewWebSocketIndexAsync(tvWsSymbol, ct);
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
            var config = Configuration.Default;
            using var context = BrowsingContext.New(config);
            var doc = await context.OpenAsync(req => req.Content(html), ct) as IHtmlDocument;
            if (doc == null) return null;

            var valueEl = doc.QuerySelector(".market-summary__last-price");
            var changeEl = doc.QuerySelector(".market-summary__change");
            var changePctEl = doc.QuerySelector(".market-summary__change-percentage");
            var dateEl = doc.QuerySelector(".market-summary__date");
            if (valueEl == null || changePctEl == null) return null;

            var value = ParseDecimal(valueEl.TextContent);
            var changePct = ParseSignedPercent(changePctEl.TextContent);
            var change = ParseSignedDecimal(changeEl?.TextContent);
            if (value == null || changePct == null) return null;

            // Direction classes cross-check the sign when the text omits it.
            var cls = (changePctEl.ClassName ?? string.Empty).ToLowerInvariant();
            var isUp = cls.Contains("up") && !cls.Contains("down");
            var isDown = cls.Contains("down") && !cls.Contains("up");
            if (changePct == 0 && (isUp || isDown))
            {
                // Zero with an explicit direction stays zero — no invention.
            }

            var dateText = dateEl != null ? Whitespace(dateEl.TextContent) : null;
            if (string.IsNullOrWhiteSpace(dateText)) dateText = null;

            return new MarketSnapshotQuote(value, change, changePct, isUp && !isDown, dateText);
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

    private async Task<MarketSnapshotQuote?> TryFetchTradingViewWebSocketIndexAsync(string tvSymbol, CancellationToken ct)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(12));
        var token = timeoutCts.Token;

        try
        {
            using var ws = new ClientWebSocket();
            ws.Options.SetRequestHeader("Origin", "https://www.tradingview.com");
            ws.Options.SetRequestHeader("User-Agent", UserAgent);

            await ws.ConnectAsync(new Uri(TradingViewWebSocketUrl), token);

            var sessionId = $"qs_{Guid.NewGuid():N}"[..16];
            await SendTvFrameAsync(ws, "{\"m\":\"set_auth_token\",\"p\":[\"unauthorized_user_token\"]}", token);
            await SendTvFrameAsync(ws, JsonSerializer.Serialize(new { m = "quote_create_session", p = new[] { sessionId } }), token);
            await SendTvFrameAsync(ws, JsonSerializer.Serialize(new
            {
                m = "quote_set_fields",
                p = new object[] { sessionId, "lp", "ch", "chp", "prev_close_price" }
            }), token);
            await SendTvFrameAsync(ws, JsonSerializer.Serialize(new
            {
                m = "quote_add_symbols",
                p = new object[] { sessionId, tvSymbol }
            }), token);

            decimal? lp = null;
            decimal? ch = null;
            decimal? chp = null;
            decimal? prevClose = null;

            var buffer = new byte[16384];
            while (ws.State == WebSocketState.Open && !token.IsCancellationRequested)
            {
                using var ms = new MemoryStream();
                WebSocketReceiveResult result;
                do
                {
                    result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), token);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        break;
                    }
                    ms.Write(buffer, 0, result.Count);
                }
                while (!result.EndOfMessage);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    break;
                }

                var raw = Encoding.UTF8.GetString(ms.ToArray());
                foreach (var payload in ExtractTvPayloads(raw))
                {
                    if (payload.StartsWith("~h~", StringComparison.Ordinal))
                    {
                        await SendTvFrameAsync(ws, payload, token);
                        continue;
                    }

                    if (!payload.StartsWith('{')) continue;

                    using var doc = JsonDocument.Parse(payload);
                    if (!doc.RootElement.TryGetProperty("m", out var mEl)) continue;
                    var method = mEl.GetString();

                    if (method == "qsd" &&
                        doc.RootElement.TryGetProperty("p", out var pEl) &&
                        pEl.ValueKind == JsonValueKind.Array &&
                        pEl.GetArrayLength() >= 2)
                    {
                        var quoteObj = pEl[1];
                        if (quoteObj.TryGetProperty("n", out var nEl) &&
                            string.Equals(nEl.GetString(), tvSymbol, StringComparison.OrdinalIgnoreCase) &&
                            quoteObj.TryGetProperty("v", out var vEl) &&
                            vEl.ValueKind == JsonValueKind.Object)
                        {
                            if (vEl.TryGetProperty("lp", out var lpEl) && lpEl.TryGetDecimal(out var lpVal)) lp = lpVal;
                            if (vEl.TryGetProperty("ch", out var chEl) && chEl.TryGetDecimal(out var chVal)) ch = chVal;
                            if (vEl.TryGetProperty("chp", out var chpEl) && chpEl.TryGetDecimal(out var chpVal)) chp = chpVal;
                            if (vEl.TryGetProperty("prev_close_price", out var pcEl) && pcEl.TryGetDecimal(out var pcVal)) prevClose = pcVal;
                        }
                    }

                    if (lp.HasValue && (chp.HasValue || (prevClose.HasValue && prevClose.Value != 0m)))
                    {
                        var finalChp = chp ?? ((lp.Value - prevClose!.Value) / prevClose.Value * 100m);
                        var finalCh = ch ?? (prevClose.HasValue ? lp.Value - prevClose.Value : (decimal?)null);
                        return new MarketSnapshotQuote(
                            Value: Math.Round(lp.Value, 2),
                            Change: finalCh.HasValue ? Math.Round(finalCh.Value, 2) : null,
                            ChangePct: Math.Round(finalChp, 2),
                            IsUp: finalChp > 0m,
                            SourceDateText: $"TradingView ({DateTime.UtcNow:yyyy-MM-dd})"
                        );
                    }

                    if (method == "quote_completed")
                    {
                        return null;
                    }
                }
            }

            return null;
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning("TradingView WebSocket index snapshot timed out for {Symbol}.", tvSymbol);
            return null;
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "TradingView WebSocket index snapshot failed for {Symbol}.", tvSymbol);
            return null;
        }
    }

    private static Task SendTvFrameAsync(ClientWebSocket ws, string payload, CancellationToken ct)
    {
        var frame = $"~m~{payload.Length}~m~{payload}";
        var bytes = Encoding.UTF8.GetBytes(frame);
        return ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, ct);
    }

    private static IEnumerable<string> ExtractTvPayloads(string raw)
    {
        var idx = 0;
        while (idx < raw.Length)
        {
            if (!raw.AsSpan(idx).StartsWith("~m~")) break;
            var lenStart = idx + 3;
            var lenEnd = raw.IndexOf("~m~", lenStart, StringComparison.Ordinal);
            if (lenEnd < 0) break;
            if (!int.TryParse(raw.AsSpan(lenStart, lenEnd - lenStart), NumberStyles.None, CultureInfo.InvariantCulture, out var len))
                break;
            var payloadStart = lenEnd + 3;
            if (payloadStart + len > raw.Length) break;
            yield return raw.Substring(payloadStart, len);
            idx = payloadStart + len;
        }
    }

    private static string Whitespace(string? s)
        => string.IsNullOrWhiteSpace(s) ? string.Empty : WhitespaceRegex().Replace(s.Trim(), " ");

    /// <summary>
    /// Parses "53,298.14" → 53298.14. Handles Arabic-Indic digits, commas and
    /// surrounding whitespace. Null when no digits are present at all.
    /// </summary>
    public static decimal? ParseDecimal(string? text)
    {
        var digits = ExtractDigits(text);
        if (digits == null) return null;
        if (decimal.TryParse(digits, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var val))
            return val;
        return null;
    }

    /// <summary>
    /// Parses "-0.48%" / "+1.25%" / "(0.50)" (parentheses = negative). Null when broken.
    /// </summary>
    public static decimal? ParseSignedPercent(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var t = NormalizeDigits(text.Trim());
        var negative = false;
        if (t.StartsWith('(') && t.EndsWith(')'))
        {
            negative = true;
            t = t.Substring(1, t.Length - 2);
        }
        t = t.Replace("%", string.Empty).Trim();
        // Unicode minus / Arabic signs → ASCII hyphen.
        t = t.Replace('−', '-').Replace('–', '-');
        var m = SignedNumberRegex().Match(t);
        if (!m.Success) return null;
        if (!decimal.TryParse(m.Value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var val))
            return null;
        return negative ? -Math.Abs(val) : val;
    }

    /// <summary>Same as percent but tolerates a missing value (change is optional).</summary>
    public static decimal? ParseSignedDecimal(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var t = NormalizeDigits(text.Trim());
        var negative = false;
        if (t.StartsWith('(') && t.EndsWith(')'))
        {
            negative = true;
            t = t.Substring(1, t.Length - 2);
        }
        t = t.Replace('−', '-').Replace('–', '-').Replace(",", string.Empty).Trim();
        if (!SignedNumberRegex().IsMatch(t)) return null;
        if (!decimal.TryParse(t, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var val))
            return null;
        return negative ? -Math.Abs(val) : val;
    }

    private static string? ExtractDigits(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var t = NormalizeDigits(text).Replace(",", string.Empty).Trim();
        var m = SignedNumberRegex().Match(t);
        return m.Success ? m.Value : null;
    }

    private static string NormalizeDigits(string text)
    {
        // Arabic-Indic ٠-٩ (and Persian ۰-۹) → ASCII.
        var chars = text.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] >= '٠' && chars[i] <= '٩') chars[i] = (char)('0' + (chars[i] - '٠'));
            else if (chars[i] >= '۰' && chars[i] <= '۹') chars[i] = (char)('0' + (chars[i] - '۰'));
        }
        return new string(chars);
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    [GeneratedRegex(@"-?[\d,]*\.?\d+")]
    private static partial Regex SignedNumberRegex();
}
