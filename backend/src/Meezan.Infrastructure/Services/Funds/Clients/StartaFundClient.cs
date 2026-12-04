using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using AngleSharp;
using AngleSharp.Html.Dom;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Models.Funds;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Services.Funds.Clients;

/// <summary>
/// Scrapes Egyptian mutual funds from Starta Markets (https://startamarkets.com/Funds)
/// via its hub JSON API (/api/v1/funds?market=EGX&view=hub) with HTML table fallback,
/// and fetches historical NAV series from /api/v1/funds/{id}/nav.
/// </summary>
public sealed class StartaFundClient : ISndukFundClient
{
    private const string HubApiUrl = "https://startamarkets.com/api/v1/funds?market=EGX&view=hub";
    private const string FundsPageUrl = "https://startamarkets.com/Funds";
    private const string NavUrlTemplate = "https://startamarkets.com/api/v1/funds/{0}/nav?limit=365&adjust=units";
    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";

    private readonly HttpClient _http;
    private readonly ILogger<StartaFundClient> _logger;

    public StartaFundClient(HttpClient http, ILogger<StartaFundClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<SndukFundListResponse?> GetFundListAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, HubApiUrl);
            req.Headers.Add("User-Agent", UserAgent);
            req.Headers.Add("Accept", "application/json");
            req.Headers.Referrer = new Uri(FundsPageUrl);

            using var res = await _http.SendAsync(req, cancellationToken);
            if (res.IsSuccessStatusCode)
            {
                var json = await res.Content.ReadAsStringAsync(cancellationToken);
                var parsed = ParseStartaFundsJson(json);
                if (parsed.Funds.Length > 0)
                {
                    _logger.LogInformation("Loaded {Count} funds from Starta Markets hub API.", parsed.Funds.Length);
                    return parsed;
                }
            }
            else
            {
                _logger.LogWarning("Starta Markets hub API returned HTTP {Status}. Trying HTML fallback.", (int)res.StatusCode);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Starta Markets hub API failed. Trying HTML fallback.");
        }

        using var htmlReq = new HttpRequestMessage(HttpMethod.Get, FundsPageUrl);
        htmlReq.Headers.Add("User-Agent", UserAgent);
        htmlReq.Headers.Add("Accept", "text/html,application/xhtml+xml");

        using var htmlRes = await _http.SendAsync(htmlReq, cancellationToken);
        htmlRes.EnsureSuccessStatusCode();
        var html = await htmlRes.Content.ReadAsStringAsync(cancellationToken);
        var fallback = await ParseStartaFundsHtmlAsync(html, cancellationToken);
        _logger.LogInformation("Loaded {Count} funds from Starta Markets HTML fallback.", fallback.Funds.Length);
        return fallback;
    }

    public async Task<SndukPerformanceResponse?> GetFundPerformanceAsync(
        long fundId,
        string timeframe = "1Y",
        CancellationToken cancellationToken = default)
    {
        var url = string.Format(CultureInfo.InvariantCulture, NavUrlTemplate, fundId);
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Add("User-Agent", UserAgent);
            req.Headers.Add("Accept", "application/json");
            req.Headers.Referrer = new Uri(FundsPageUrl);

            using var res = await _http.SendAsync(req, cancellationToken);
            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("Starta NAV history for fund {FundId} returned HTTP {Status}.", fundId, (int)res.StatusCode);
                return null;
            }

            var json = await res.Content.ReadAsStringAsync(cancellationToken);
            return ParseStartaNavHistoryJson(json);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Failed to fetch Starta NAV history for fund {FundId}.", fundId);
            return null;
        }
    }

    public Task<SndukAnalysisResponse?> GetFundAnalysisAsync(long fundId, CancellationToken cancellationToken = default)
        => Task.FromResult<SndukAnalysisResponse?>(null);

    public Task<SndukCompetingResponse?> GetFundCompetingAsync(long fundId, CancellationToken cancellationToken = default)
        => Task.FromResult<SndukCompetingResponse?>(null);

    public static SndukFundListResponse ParseStartaFundsJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new SndukFundListResponse();
        }

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        JsonElement arrayEl = root;

        if (root.ValueKind == JsonValueKind.Object)
        {
            if (root.TryGetProperty("funds", out var f) && f.ValueKind == JsonValueKind.Array)
                arrayEl = f;
            else if (root.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Array)
                arrayEl = d;
            else
                return new SndukFundListResponse();
        }

        if (arrayEl.ValueKind != JsonValueKind.Array)
        {
            return new SndukFundListResponse();
        }

        var list = new List<SndukFundDto>();
        foreach (var item in arrayEl.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) continue;

            var rawId = GetString(item, "fund_id", "id", "symbol");
            long.TryParse(rawId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numId);

            var nameAr = GetString(item, "display_name_ar", "fund_name", "name_ar", "name");
            var nameEn = GetString(item, "display_name_en", "fund_name_en", "name_en");
            var latestNav = GetString(item, "latest_nav", "nav", "current_price");

            if (string.IsNullOrWhiteSpace(rawId) || (string.IsNullOrWhiteSpace(nameAr) && string.IsNullOrWhiteSpace(nameEn)))
                continue;

            var dto = new SndukFundDto
            {
                Id = numId,
                PublicId = rawId,
                Code = rawId,
                Slug = GetString(item, "slug"),
                Name = nameAr ?? nameEn ?? string.Empty,
                NameEn = nameEn ?? nameAr,
                AssetManagerName = GetString(item, "manager_name", "owner_name", "manager", "issuer"),
                AssetManagerNameEn = GetString(item, "manager_name_en", "owner_name_en", "manager", "issuer_en"),
                Type = GetString(item, "fund_type", "type"),
                TypeNameAr = GetString(item, "fund_type_label_ar"),
                TypeNameEn = GetString(item, "fund_type_label_en", "fund_type"),
                RiskLevel = GetString(item, "risk_level_en", "risk_level"),
                IsIslamic = GetBool(item, "is_shariah", "is_islamic"),
                IsActive = true,
                CurrentPrice = latestNav,
                Currency = GetString(item, "currency") ?? "EGP",
                Aum = GetString(item, "aum_millions", "aum"),
                ManagementFee = GetString(item, "management_fee"),
                LogoUrl = GetString(item, "logo_url"),
                UpdatedAt = GetString(item, "last_nav_date", "last_update_date", "last_updated"),
                Returns = new SndukReturnsDto
                {
                    M3 = GetString(item, "returns_3m", "profit_3month"),
                    Y1 = GetString(item, "returns_1y", "one_year_return"),
                    Y3 = GetString(item, "returns_3y", "three_year_return")
                }
            };
            list.Add(dto);
        }

        return new SndukFundListResponse { Funds = list.ToArray() };
    }

    public static async Task<SndukFundListResponse> ParseStartaFundsHtmlAsync(string html, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return new SndukFundListResponse();
        }

        var config = Configuration.Default;
        using var context = BrowsingContext.New(config);
        var doc = await context.OpenAsync(req => req.Content(html), ct) as IHtmlDocument;
        if (doc is null) return new SndukFundListResponse();

        var list = new List<SndukFundDto>();
        var rows = doc.QuerySelectorAll("article.ftable-row");

        foreach (var row in rows)
        {
            var href = row.GetAttribute("data-fund-href") ?? string.Empty;
            var compareId = row.QuerySelector("[data-compare-fund]")?.GetAttribute("data-compare-fund")?.Trim();
            var idMatch = Regex.Match(href, @"/[Ff]unds/(\d+)");
            var rawId = !string.IsNullOrWhiteSpace(compareId)
                ? compareId
                : (idMatch.Success ? idMatch.Groups[1].Value : string.Empty);

            long.TryParse(rawId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numId);
            if (numId == 0 && string.IsNullOrWhiteSpace(rawId)) continue;

            var nameEl = row.QuerySelector(".ftable-name");
            var name = (nameEl?.GetAttribute("title") ?? nameEl?.TextContent ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(name)) continue;

            var manager = row.QuerySelector(".ftable-fundcell .text-xs.text-muted")?.TextContent?.Trim();
            var typeText = row.QuerySelector("[data-mob-label='Type']")?.TextContent?.Trim();
            var riskText = row.QuerySelector("[data-mob-label='Risk']")?.TextContent?.Trim();
            var navRaw = row.QuerySelector("[data-mob-label='NAV'] .ftable-num")?.TextContent?.Trim();
            var ret3m = CleanPct(row.QuerySelector("[data-mob-label='3M'] .ftable-num")?.TextContent);
            var ret1y = CleanPct(row.QuerySelector("[data-mob-label='1Y'] .ftable-num")?.TextContent);
            var ret3y = CleanPct(row.QuerySelector("[data-mob-label='3Y'] .ftable-num")?.TextContent);

            var (navVal, currency) = ParseNavCell(navRaw);
            var slug = href.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();

            list.Add(new SndukFundDto
            {
                Id = numId,
                PublicId = rawId,
                Code = rawId,
                Slug = slug,
                Name = name,
                NameEn = name,
                AssetManagerName = manager,
                AssetManagerNameEn = manager,
                Type = typeText,
                TypeNameEn = typeText,
                RiskLevel = riskText,
                IsActive = true,
                CurrentPrice = navVal,
                Currency = currency,
                Returns = new SndukReturnsDto { M3 = ret3m, Y1 = ret1y, Y3 = ret3y }
            });
        }

        return new SndukFundListResponse { Funds = list.ToArray() };
    }

    public static SndukPerformanceResponse ParseStartaNavHistoryJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new SndukPerformanceResponse();
        }

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        JsonElement arrayEl = root;
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Array)
        {
            arrayEl = d;
        }

        if (arrayEl.ValueKind != JsonValueKind.Array)
        {
            return new SndukPerformanceResponse();
        }

        var points = new List<SndukPricePointDto>();
        foreach (var item in arrayEl.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) continue;
            var date = GetString(item, "date", "nav_date", "as_of_date");
            var price = GetString(item, "nav_adjusted", "nav", "price", "value");
            if (string.IsNullOrWhiteSpace(date) || string.IsNullOrWhiteSpace(price)) continue;
            points.Add(new SndukPricePointDto { Date = date, Price = price });
        }

        return new SndukPerformanceResponse { Data = points.ToArray() };
    }

    private static string? GetString(JsonElement obj, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (!obj.TryGetProperty(k, out var prop)) continue;
            if (prop.ValueKind == JsonValueKind.String)
            {
                var s = prop.GetString()?.Trim();
                if (!string.IsNullOrEmpty(s)) return s;
            }
            else if (prop.ValueKind == JsonValueKind.Number)
            {
                return prop.GetRawText();
            }
        }
        return null;
    }

    private static bool? GetBool(JsonElement obj, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (!obj.TryGetProperty(k, out var prop)) continue;
            if (prop.ValueKind == JsonValueKind.True) return true;
            if (prop.ValueKind == JsonValueKind.False) return false;
            if (prop.ValueKind == JsonValueKind.Number) return prop.GetInt32() != 0;
            if (prop.ValueKind == JsonValueKind.String && bool.TryParse(prop.GetString(), out var b)) return b;
        }
        return null;
    }

    private static (string? Nav, string Currency) ParseNavCell(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return (null, "EGP");
        var currency = raw.Contains("USD", StringComparison.OrdinalIgnoreCase) ? "USD" : "EGP";
        var cleaned = Regex.Replace(raw, @"[^\d.\-]", "");
        return (string.IsNullOrWhiteSpace(cleaned) ? null : cleaned, currency);
    }

    private static string? CleanPct(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.Contains('—')) return null;
        var cleaned = raw.Replace("%", "").Replace("+", "").Trim();
        return string.IsNullOrWhiteSpace(cleaned) ? null : cleaned;
    }
}
