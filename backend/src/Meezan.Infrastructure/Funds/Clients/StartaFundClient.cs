using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Models.Funds;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Meezan.Infrastructure.Funds.Clients;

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
        => StartaFundsResponseParser.ParseFundsJson(json);

    public static Task<SndukFundListResponse> ParseStartaFundsHtmlAsync(string html, CancellationToken ct)
        => StartaFundsResponseParser.ParseFundsHtmlAsync(html, ct);

    public static SndukPerformanceResponse ParseStartaNavHistoryJson(string json)
        => StartaFundsResponseParser.ParseNavHistoryJson(json);
}
