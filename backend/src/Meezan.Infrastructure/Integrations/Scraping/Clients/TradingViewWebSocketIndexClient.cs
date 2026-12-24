using Meezan.Application.Common.Interfaces.Integrations;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

internal static class TradingViewWebSocketIndexClient
{
    private const string TradingViewWebSocketUrl = "wss://data.tradingview.com/socket.io/websocket";
    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";

    public static async Task<MarketSnapshotQuote?> TryFetchAsync(
        string tvSymbol,
        ILogger logger,
        CancellationToken ct)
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
                p = new object[] { sessionId, "lp", "ch", "chp", "prev_close_price", "lp_time" }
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
            DateTime? tradedAt = null;

            var buffer = new byte[16384];
            while (ws.State == WebSocketState.Open && !token.IsCancellationRequested)
            {
                using var ms = new MemoryStream();
                WebSocketReceiveResult result;
                do
                {
                    result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), token);
                    if (result.MessageType == WebSocketMessageType.Close) break;
                    ms.Write(buffer, 0, result.Count);
                }
                while (!result.EndOfMessage);

                if (result.MessageType == WebSocketMessageType.Close) break;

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
                            if (vEl.TryGetProperty("lp_time", out var timeEl) && timeEl.TryGetInt64(out var seconds)) tradedAt = DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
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
                            SourceDateText: $"TradingView ({DateTime.UtcNow:yyyy-MM-dd})",
                            TradedAt: tradedAt
                        );
                    }

                    if (method == "quote_completed") return null;
                }
            }

            return null;
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning("TradingView WebSocket index snapshot timed out for {Symbol}.", tvSymbol);
            return null;
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "TradingView WebSocket index snapshot failed for {Symbol}.", tvSymbol);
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
}
