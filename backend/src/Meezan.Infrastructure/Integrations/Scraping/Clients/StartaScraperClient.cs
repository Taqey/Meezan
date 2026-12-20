using Meezan.Application.Common.Interfaces.Integrations;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

/// <summary>
/// Scrapes Starta Markets (https://startamarkets.com/companies) for EGX market data and daily quotes.
/// Replaces Mubasher as the primary price and quote scraper source.
/// </summary>
public class StartaScraperClient : IStockScraperClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<StartaScraperClient> _logger;
    private readonly MubasherScraperClient _mubasherClient;

    private const string CompaniesUrl = "https://startamarkets.com/companies";
    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";

    // In-memory cache for bulk runs so all 240+ stocks reuse the single table download
    private static readonly ConcurrentDictionary<string, StartaCompanyQuote> CachedQuotes = new(StringComparer.OrdinalIgnoreCase);
    private static DateTime _cacheTimestamp = DateTime.MinValue;
    private static readonly TimeSpan CacheValidity = TimeSpan.FromMinutes(2);
    private static readonly SemaphoreSlim CacheLock = new(1, 1);

    // Known symbol aliases from Starta to our Meezan DB tickers
    private static readonly Dictionary<string, string> StartaToDbAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        { "EGS385S1C012", "FERC" },
        { "AIH", "AIHC" },
        { "NDRL", "NDRL." },
        { "KORA", "KORA..." }
    };

    public StartaScraperClient(
        HttpClient httpClient,
        ILogger<StartaScraperClient> logger,
        MubasherScraperClient mubasherClient)
    {
        _httpClient = httpClient;
        _logger = logger;
        _mubasherClient = mubasherClient;
    }

    /// <summary>
    /// Scrapes market data for one stock ticker from Starta Markets.
    /// Note: NAPR is fetched specifically from Mubasher as instructed.
    /// </summary>
    public async Task<ScrapedMarketData?> ScrapeMarketDataAsync(string ticker, CancellationToken ct = default)
    {
        if (ticker.Equals("NAPR", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("StartaScraperClient: Routing NAPR exclusively to MubasherScraperClient.");
            return await _mubasherClient.ScrapeMarketDataAsync(ticker, ct);
        }

        await EnsureQuotesLoadedAsync(ct);

        if (!TryGetQuote(ticker, out var quote) || quote.Price is null)
        {
            _logger.LogInformation("Starta Markets: {Ticker} missing or has no price; falling back to MubasherScraperClient.", ticker);
            return await _mubasherClient.ScrapeMarketDataAsync(ticker, ct);
        }

        // Return market data containing the latest price and quote status
        return new ScrapedMarketData(
            Ticker: ticker,
            NominalValue: null,
            MarketValue: null, // Market cap is computed by Meezan from price * shares
            BookValue: null,
            PbRatio: null,
            Eps: null,
            PeRatio: null,
            SharesOutstanding: null,
            Currency: quote.Currency ?? "EGP",
            High: null,
            Low: null,
            Open: null,
            ClosingPrice: quote.Price,
            SourceLastUpdateText: quote.IsStale ? "StaleQuote" : "StartaMarkets",
            IsNotFound: false
        );
    }

    /// <summary>
    /// Scrapes support/resistance & daily change levels for one stock ticker.
    /// Starta provides the official daily change percentage.
    /// Note: NAPR is fetched specifically from Mubasher as instructed.
    /// </summary>
    public async Task<ScrapedSupportResistance?> ScrapeSupportResistanceAsync(string ticker, CancellationToken ct = default)
    {
        if (ticker.Equals("NAPR", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("StartaScraperClient: Routing NAPR support/resistance exclusively to MubasherScraperClient.");
            return await _mubasherClient.ScrapeSupportResistanceAsync(ticker, ct);
        }

        await EnsureQuotesLoadedAsync(ct);

        if (!TryGetQuote(ticker, out var quote))
        {
            _logger.LogInformation("Starta Markets: {Ticker} missing from companies list; falling back to MubasherScraperClient for S/R.", ticker);
            return await _mubasherClient.ScrapeSupportResistanceAsync(ticker, ct);
        }

        var mubasherSr = await _mubasherClient.ScrapeSupportResistanceAsync(ticker, ct);

        return new ScrapedSupportResistance(
            Ticker: ticker,
            LastPrice: quote.Price ?? mubasherSr?.LastPrice,
            ChangePct: quote.ChangePct ?? mubasherSr?.ChangePct ?? 0m,
            Pivot: mubasherSr?.Pivot,
            R1: mubasherSr?.R1,
            R2: mubasherSr?.R2,
            S1: mubasherSr?.S1,
            S2: mubasherSr?.S2
        );
    }

    private bool TryGetQuote(string ticker, out StartaCompanyQuote quote)
    {
        // 1. Direct lookup
        if (CachedQuotes.TryGetValue(ticker, out quote!))
        {
            return true;
        }

        // 2. Reverse lookup in aliases (if caller passed a DB ticker or Starta symbol)
        foreach (var (startaSym, dbTicker) in StartaToDbAliases)
        {
            if (string.Equals(ticker, dbTicker, StringComparison.OrdinalIgnoreCase))
            {
                if (CachedQuotes.TryGetValue(startaSym, out quote!))
                {
                    return true;
                }
            }
        }

        quote = null!;
        return false;
    }

    private async Task EnsureQuotesLoadedAsync(CancellationToken ct)
    {
        if (DateTime.UtcNow - _cacheTimestamp < CacheValidity && !CachedQuotes.IsEmpty)
        {
            return;
        }

        await CacheLock.WaitAsync(ct);
        try
        {
            if (DateTime.UtcNow - _cacheTimestamp < CacheValidity && !CachedQuotes.IsEmpty)
            {
                return;
            }

            _logger.LogInformation("Refreshing Starta Markets company list from {Url}...", CompaniesUrl);

            using var request = new HttpRequestMessage(HttpMethod.Get, CompaniesUrl);
            request.Headers.Add("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
            request.Headers.TryAddWithoutValidation("Accept-Language", "en-US,en;q=0.9");
            request.Headers.TryAddWithoutValidation("Cookie", "starta-lang=en");

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync(ct);
            var parsed = await ParseStartaCompaniesHtmlAsync(html, ct);

            CachedQuotes.Clear();
            foreach (var item in parsed)
            {
                CachedQuotes[item.Symbol] = item;
                // Also index by canonical DB alias if known
                if (StartaToDbAliases.TryGetValue(item.Symbol, out var dbAlias))
                {
                    CachedQuotes[dbAlias] = item;
                }
            }

            _cacheTimestamp = DateTime.UtcNow;
            _logger.LogInformation("Successfully cached {Count} companies from Starta Markets.", CachedQuotes.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load companies from Starta Markets: {Message}", ex.Message);
            throw;
        }
        finally
        {
            CacheLock.Release();
        }
    }

    public static Task<List<StartaCompanyQuote>> ParseStartaCompaniesHtmlAsync(string html, CancellationToken ct)
        => StartaCompaniesHtmlParser.ParseAsync(html, ct);
}

