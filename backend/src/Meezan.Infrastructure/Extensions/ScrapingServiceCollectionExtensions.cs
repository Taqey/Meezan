using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Repositories.Market;
using Meezan.Application.Common.Interfaces.Repositories.Scraping;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Infrastructure.Persistence.Repositories.Market;
using Meezan.Infrastructure.Persistence.Repositories.Scraping;
using Meezan.Infrastructure.Persistence.Repositories.Stocks;
using Meezan.Infrastructure.BackgroundJobs.Hosted;
using Meezan.Infrastructure.BackgroundJobs.Jobs;
using Meezan.Infrastructure.Integrations.Scraping.Clients;
using Meezan.Infrastructure.Integrations.Scraping.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Extensions;

public static class ScrapingServiceCollectionExtensions
{
    public static IServiceCollection AddScrapingServices(this IServiceCollection services)
    {
        // Part 4 — market data & scraping repositories
        services.AddScoped<IStockMarketDataRepository, StockMarketDataRepository>();
        services.AddScoped<IStockFairValueRepository, StockFairValueRepository>();
        services.AddScoped<IStockSupportResistanceRepository, StockSupportResistanceRepository>();
        services.AddScoped<IScrapeRunLogRepository, ScrapeRunLogRepository>();
        services.AddScoped<IScrapeBatchCommitter, ScrapeBatchCommitter>();
        services.AddScoped<IMarketSnapshotRepository, MarketSnapshotRepository>();
        services.AddScoped<ISectorDailyService, SectorDailyService>();


        // Part 4 — singleton in-memory run progress tracker (transient, not persisted)
        services.AddSingleton<IScrapeProgressTracker, ScrapeProgressTracker>();

        // Persisted job schedule settings service (singleton with in-memory caching)
        services.AddSingleton<IJobSettingsService, JobSettingsService>();

        // Part 4 — Stock scraper clients (TradingView, Mubasher, Starta) + runtime switchable router
        services.AddHttpClient<MubasherScraperClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddHttpClient<TradingViewScraperClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddHttpClient<StartaScraperClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddScoped<IStockScraperClient, SwitchableStockScraperClient>();
        services.AddHttpClient<IMubasherMarketSnapshotClient, MubasherMarketSnapshotClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Part 4 — Investing.com fallback scraper (used only when Mubasher fields are null)
        services.AddHttpClient<IInvestingScraperService, InvestingScraperClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Simply Wall St EGX growth & PEG client
        services.AddHttpClient<ISimplyWallStClient, SimplyWallStClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Part 4 — background services
        services.AddHostedService<ScrapingBackgroundService>();
        services.AddHostedService<SlowMarketDataBackgroundService>();
        services.AddHostedService<MarketSnapshotsBackgroundService>();

        return services;
    }
}
