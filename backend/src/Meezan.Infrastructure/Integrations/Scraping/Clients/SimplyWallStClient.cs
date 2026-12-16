using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

/// <summary>
/// Fetches Egyptian (EGX) growth &amp; valuation metrics from Simply Wall St's
/// public grid filter endpoint (POST /api/grid/filter?include=grid,score,info).
/// </summary>
public sealed class SimplyWallStClient : ISimplyWallStClient
{
    private const string Endpoint = "https://simplywall.st/api/grid/filter?include=grid,score,info";
    private const string Referer = "https://simplywall.st/stocks/eg/growth?page=1";
    private const string RulesJson =
        "[[\"order_by\",\"future_three_year_growth\",\"desc\"],[\"primary_flag\",\"=\",true],[\"grid_visible_flag\",\"=\",true],[\"market_cap\",\"is_not_null\"],[\"is_fund\",\"=\",false],[\"aor\",[[\"country_name\",\"in\",[\"eg\"]]]]]";

    private readonly HttpClient _http;
    private readonly ILogger<SimplyWallStClient> _logger;

    public SimplyWallStClient(HttpClient http, ILogger<SimplyWallStClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<List<SimplyWallStGrowthDto>> FetchEgxGrowthStocksAsync(CancellationToken ct = default)
    {
        var results = new List<SimplyWallStGrowthDto>();
        const int pageSize = 100;
        int offset = 0;
        int totalRecords = int.MaxValue;

        var dllPath = Path.Combine(AppContext.BaseDirectory, "libhttpcloak-windows-amd64.dll");
        var useHttpCloak = OperatingSystem.IsWindows() && File.Exists(dllPath);

        while (offset < totalRecords)
        {
            ct.ThrowIfCancellationRequested();
            var payload = JsonSerializer.Serialize(new
            {
                no_result_if_limit = false,
                offset,
                size = pageSize,
                state = "read",
                id = "0",
                rules = RulesJson,
            });

            string json;
            if (useHttpCloak)
            {
                json = PostViaHttpCloak(payload);
            }
            else
            {
                using var req = new HttpRequestMessage(HttpMethod.Post, Endpoint);
                req.Headers.TryAddWithoutValidation("Accept", "application/json");
                req.Headers.TryAddWithoutValidation("x-requested-with", "sws-services/unversioned");
                req.Headers.TryAddWithoutValidation("Origin", "https://simplywall.st");
                req.Headers.TryAddWithoutValidation("Referer", Referer);
                req.Headers.TryAddWithoutValidation("User-Agent",
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36");
                req.Content = new StringContent(payload, Encoding.UTF8, new MediaTypeHeaderValue("application/json"));

                using var res = await _http.SendAsync(req, ct);
                res.EnsureSuccessStatusCode();
                json = await res.Content.ReadAsStringAsync(ct);
            }

            var (pageItems, metaTotal) = ParseGridFilterJson(json);
            if (metaTotal > 0) totalRecords = metaTotal;
            if (pageItems.Count == 0) break;

            results.AddRange(pageItems);
            offset += pageItems.Count;
            if (pageItems.Count < pageSize) break;
        }

        _logger.LogInformation("Fetched {Count} EGX growth stocks from Simply Wall St.", results.Count);
        return results;
    }

    public static (List<SimplyWallStGrowthDto> Items, int TotalRecords) ParseGridFilterJson(string json)
    {
        var items = new List<SimplyWallStGrowthDto>();
        if (string.IsNullOrWhiteSpace(json)) return (items, 0);

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        int total = 0;
        if (root.TryGetProperty("meta", out var meta) &&
            meta.TryGetProperty("total_records", out var tr) &&
            tr.TryGetInt32(out var totalVal))
        {
            total = totalVal;
        }

        if (!root.TryGetProperty("data", out var dataEl) || dataEl.ValueKind != JsonValueKind.Array)
            return (items, total);

        foreach (var row in dataEl.EnumerateArray())
        {
            var ticker = row.TryGetProperty("ticker_symbol", out var ts) ? ts.GetString()?.Trim().ToUpperInvariant() : null;
            var name = row.TryGetProperty("name", out var nm) ? nm.GetString()?.Trim() : null;
            if (string.IsNullOrWhiteSpace(ticker)) continue;

            if (!row.TryGetProperty("grid", out var grid) || !grid.TryGetProperty("data", out var g))
                continue;

            var price = GetDecimal(g, "share_price");
            var pe = GetDecimal(g, "pe");
            var earnFrac = GetDecimal(g, "net_income_growth_annual") ?? GetDecimal(g, "growth_3y");
            var revFrac = GetDecimal(g, "revenue_growth_annual");

            decimal? earnPct = earnFrac.HasValue ? Math.Round(earnFrac.Value * 100m, 2) : null;
            decimal? revPct = revFrac.HasValue ? Math.Round(revFrac.Value * 100m, 2) : null;
            decimal? peg = PegCalculator.Compute(pe, earnPct);

            items.Add(new SimplyWallStGrowthDto(
                Ticker: ticker,
                CompanyName: name ?? ticker,
                SharePrice: price,
                PeRatio: pe,
                EarningsGrowthPct: earnPct,
                RevenueGrowthPct: revPct,
                PegRatio: peg
            ));
        }

        return (items, total);
    }

    private static decimal? GetDecimal(JsonElement obj, string prop)
    {
        if (!obj.TryGetProperty(prop, out var el) || el.ValueKind != JsonValueKind.Number)
            return null;
        return el.TryGetDecimal(out var d) ? d : null;
    }

    // ── Optional httpcloak P/Invoke for Cloudflare TLS fingerprint ───────────
    private static string PostViaHttpCloak(string bodyJson)
    {
        var sessionConfig = "{\"preset\":\"chrome-latest\"}";
        var sessionId = httpcloak_session_new(sessionConfig);
        if (sessionId <= 0)
            throw new InvalidOperationException("Failed to initialize httpcloak session.");

        try
        {
            var reqObj = new
            {
                method = "POST",
                url = Endpoint,
                headers = new Dictionary<string, string>
                {
                    ["accept"] = "application/json",
                    ["content-type"] = "application/json",
                    ["x-requested-with"] = "sws-services/unversioned",
                    ["origin"] = "https://simplywall.st",
                    ["referer"] = Referer,
                    ["accept-language"] = "en-US,en;q=0.9",
                },
                body = bodyJson,
                timeout = 30,
            };

            var respPtr = httpcloak_request_raw(sessionId, JsonSerializer.Serialize(reqObj));
            if (respPtr == IntPtr.Zero)
                throw new InvalidOperationException("httpcloak_request_raw returned null.");

            try
            {
                var bodyLen = httpcloak_response_get_body_len(respPtr);
                var buf = new byte[Math.Max(0, bodyLen)];
                if (bodyLen > 0)
                {
                    httpcloak_response_copy_body_to(respPtr, buf, bodyLen);
                }
                return Encoding.UTF8.GetString(buf);
            }
            finally
            {
                httpcloak_response_free(respPtr);
            }
        }
        finally
        {
            httpcloak_session_free(sessionId);
        }
    }

    [DllImport("libhttpcloak-windows-amd64.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern long httpcloak_session_new([MarshalAs(UnmanagedType.LPUTF8Str)] string configJson);

    [DllImport("libhttpcloak-windows-amd64.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr httpcloak_request_raw(long sessionId, [MarshalAs(UnmanagedType.LPUTF8Str)] string reqJson);

    [DllImport("libhttpcloak-windows-amd64.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int httpcloak_response_get_body_len(IntPtr respPtr);

    [DllImport("libhttpcloak-windows-amd64.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void httpcloak_response_copy_body_to(IntPtr respPtr, [Out] byte[] buf, int len);

    [DllImport("libhttpcloak-windows-amd64.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void httpcloak_response_free(IntPtr respPtr);

    [DllImport("libhttpcloak-windows-amd64.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void httpcloak_session_free(long sessionId);
}
