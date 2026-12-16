using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

/// <summary>
/// Runtime-switchable <see cref="IStockScraperClient"/> whose active provider is controlled
/// by the <c>SCRAPER_STOCKS_PROVIDER</c> row in <c>SystemSettings</c>
/// (<c>TradingView</c>, <c>Mubasher</c>, <c>Starta</c>, or <c>Auto</c>).
/// </summary>
public sealed class SwitchableStockScraperClient : IStockScraperClient
{
    public const string ProviderSettingKey = "SCRAPER_STOCKS_PROVIDER";

    private readonly TradingViewScraperClient _tradingView;
    private readonly MubasherScraperClient _mubasher;
    private readonly StartaScraperClient _starta;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SwitchableStockScraperClient> _logger;

    private static string _cachedProvider = "TradingView";
    private static DateTime _cacheExpiresUtc = DateTime.MinValue;
    private static readonly SemaphoreSlim ProviderLock = new(1, 1);

    public SwitchableStockScraperClient(
        TradingViewScraperClient tradingView,
        MubasherScraperClient mubasher,
        StartaScraperClient starta,
        IServiceScopeFactory scopeFactory,
        ILogger<SwitchableStockScraperClient> logger)
    {
        _tradingView = tradingView;
        _mubasher = mubasher;
        _starta = starta;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public static string NormalizeProvider(string? raw)
    {
        var v = (raw ?? string.Empty).Trim().ToLowerInvariant();
        return v switch
        {
            "mubasher" => "Mubasher",
            "starta" => "Starta",
            "auto" => "Auto",
            _ => "TradingView"
        };
    }

    public async Task<ScrapedMarketData?> ScrapeMarketDataAsync(string ticker, CancellationToken ct = default)
    {
        var provider = await GetActiveProviderAsync(ct);
        return provider switch
        {
            "Mubasher" => await _mubasher.ScrapeMarketDataAsync(ticker, ct),
            "Starta" => await _starta.ScrapeMarketDataAsync(ticker, ct),
            "Auto" => await ScrapeMarketDataAutoAsync(ticker, ct),
            _ => await _tradingView.ScrapeMarketDataAsync(ticker, ct)
        };
    }

    public async Task<ScrapedSupportResistance?> ScrapeSupportResistanceAsync(string ticker, CancellationToken ct = default)
    {
        var provider = await GetActiveProviderAsync(ct);
        return provider switch
        {
            "Mubasher" => await _mubasher.ScrapeSupportResistanceAsync(ticker, ct),
            "Starta" => await _starta.ScrapeSupportResistanceAsync(ticker, ct),
            "Auto" => await ScrapeSupportResistanceAutoAsync(ticker, ct),
            _ => await _tradingView.ScrapeSupportResistanceAsync(ticker, ct)
        };
    }

    private async Task<ScrapedMarketData?> ScrapeMarketDataAutoAsync(string ticker, CancellationToken ct)
    {
        var tv = await _tradingView.ScrapeMarketDataAsync(ticker, ct);
        if (tv is not null && tv.ClosingPrice is not null) return tv;

        var mub = await _mubasher.ScrapeMarketDataAsync(ticker, ct);
        if (mub is not null && mub.ClosingPrice is not null) return mub;

        return await _starta.ScrapeMarketDataAsync(ticker, ct);
    }

    private async Task<ScrapedSupportResistance?> ScrapeSupportResistanceAutoAsync(string ticker, CancellationToken ct)
    {
        var tv = await _tradingView.ScrapeSupportResistanceAsync(ticker, ct);
        if (tv is not null && (tv.S1 is not null || tv.LastPrice is not null)) return tv;

        var mub = await _mubasher.ScrapeSupportResistanceAsync(ticker, ct);
        if (mub is not null && (mub.S1 is not null || mub.LastPrice is not null)) return mub;

        return await _starta.ScrapeSupportResistanceAsync(ticker, ct);
    }

    private async Task<string> GetActiveProviderAsync(CancellationToken ct)
    {
        if (DateTime.UtcNow < _cacheExpiresUtc)
            return _cachedProvider;

        await ProviderLock.WaitAsync(ct);
        try
        {
            if (DateTime.UtcNow < _cacheExpiresUtc)
                return _cachedProvider;

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var raw = await db.SystemSettings
                .AsNoTracking()
                .Where(s => s.Key == ProviderSettingKey)
                .Select(s => s.Value)
                .FirstOrDefaultAsync(ct);

            _cachedProvider = NormalizeProvider(raw);
            _cacheExpiresUtc = DateTime.UtcNow.AddSeconds(10);
            return _cachedProvider;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not read {Key}; keeping provider {Provider}.", ProviderSettingKey, _cachedProvider);
            return _cachedProvider;
        }
        finally
        {
            ProviderLock.Release();
        }
    }
}
