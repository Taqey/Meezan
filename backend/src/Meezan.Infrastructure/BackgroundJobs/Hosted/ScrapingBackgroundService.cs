using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Application.Features.Scraping.Commands.RunCombinedScrape;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.BackgroundJobs.Hosted;

/// <summary>
/// Runs the live price + support/resistance scrape once per EGX trading day at 16:00 Cairo time
/// (Africa/Cairo = UTC+2, or UTC+3 during DST — we use the TimeZoneInfo API which handles this automatically).
/// </summary>
public class ScrapingBackgroundService : BackgroundService
{
    private static readonly TimeOnly RunTime = new(16, 0, 0); // 4:00 PM Cairo

    private readonly IServiceProvider _serviceProvider;
    private readonly IJobSettingsService _jobSettings;
    private readonly ILogger<ScrapingBackgroundService> _logger;

    public ScrapingBackgroundService(
        IServiceProvider serviceProvider,
        IJobSettingsService jobSettings,
        ILogger<ScrapingBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _jobSettings = jobSettings;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "ScrapingBackgroundService started. Daily run scheduled at {RunTime} Cairo time.", RunTime);

        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = ComputeDelayUntilNextRun();
            _logger.LogInformation(
                "Next scrape scheduled in {Minutes} minutes (at {RunTime} Cairo time).",
                (int)delay.TotalMinutes, RunTime);

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            if (!_jobSettings.IsEnabled("LiveDaily"))
            {
                _logger.LogInformation("ScrapingBackgroundService: scheduled run skipped because LiveDaily job is disabled.");
                continue;
            }

            _logger.LogInformation("ScrapingBackgroundService: triggering daily live scrape run.");
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var result = await mediator.Send(
                    new RunCombinedScrapeCommand(
                        TriggeredBy: "Scheduled-LiveDaily",
                        Bucket: ScrapeDataBucket.LiveDaily),
                    stoppingToken);

                if (result.IsSuccess && result.Data is not null)
                {
                    _logger.LogInformation(
                        "Daily scrape completed. Stocks: {Total}, Succeeded: {Succeeded}, Failed: {Failed}, Duration: {Duration}s",
                        result.Data.TotalStocks, result.Data.Succeeded, result.Data.Failed,
                        (int)result.Data.Duration.TotalSeconds);

                    // Publish guard: if fewer than 80% of all stocks have a price for the new trading date,
                    // do not publish new sector rows, keep showing the last good day, log an error.
                    if (result.Data.TotalStocks > 0 &&
                        ((decimal)result.Data.Succeeded / result.Data.TotalStocks) < 0.80m)
                    {
                        _logger.LogError("Publish guard failed: only {Succeeded}/{Total} stocks succeeded (< 80%). Sector daily calculation skipped.",
                            result.Data.Succeeded, result.Data.TotalStocks);
                    }
                    else
                    {
                        try
                        {
                            var sectorDailyService = scope.ServiceProvider.GetRequiredService<Meezan.Application.Common.Interfaces.Repositories.Sectors.ISectorDailyService>();
                            await sectorDailyService.CalculateAsync(
                                tradingDate: CairoTimeHelper.TodayCairoDate(),
                                specificSectorIds: null,
                                triggeredBy: "LiveDailyPriceScrape",
                                ct: stoppingToken);
                            _logger.LogInformation("Daily sector calculation completed successfully as the last step of 4 PM price pull.");
                        }
                        catch (Exception calcEx)
                        {
                            _logger.LogError(calcEx, "Failed running daily sector calculation after price scrape.");
                        }
                    }

                    var invalidator = scope.ServiceProvider.GetService<IMarketCacheInvalidator>();
                    if (invalidator is not null)
                        await invalidator.InvalidateMarketAsync(stoppingToken);
                }
                else
                {
                    _logger.LogWarning("Daily scrape failed: {Error}", result.Message);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error in ScrapingBackgroundService daily live run; will retry on the next EGX trading day.");
            }
        }

        _logger.LogInformation("ScrapingBackgroundService stopped.");
    }

    /// <summary>
    /// Computes how long to wait until the next 16:00 Cairo time on Sunday-Thursday.
    /// Friday and Saturday are skipped with no scrape attempt.
    /// </summary>
    private static TimeSpan ComputeDelayUntilNextRun()
    {
        var nowUtc = DateTime.UtcNow;
        var nowCairo = CairoTimeHelper.NowCairo(nowUtc);

        var nextRunCairo = nowCairo.Date + RunTime.ToTimeSpan();
        if (nowCairo >= nextRunCairo)
        {
            nextRunCairo = nextRunCairo.AddDays(1);
        }

        while (nextRunCairo.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday)
        {
            nextRunCairo = nextRunCairo.AddDays(1);
        }

        var nextRunUtc = TimeZoneInfo.ConvertTimeToUtc(nextRunCairo, CairoTimeHelper.TimeZone);
        var delay = nextRunUtc - nowUtc;

        // Guard: should never be negative, but clamp to 0 just in case
        return delay < TimeSpan.Zero ? TimeSpan.Zero : delay;
    }
}
