using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Application.Features.Market.Commands.RefreshMarketSnapshots;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.BackgroundJobs.Hosted;

/// <summary>
/// Runs the Mubasher market snapshots scrape (indices + sectors quotes) once per EGX trading day
/// at 16:00 Cairo time (aligned with the Daily Live-Price schedule).
/// Friday and Saturday are skipped with no scrape attempt.
/// </summary>
public class MarketSnapshotsBackgroundService : BackgroundService
{
    private static readonly TimeOnly RunTime = new(16, 0, 0); // 4:00 PM Cairo

    private readonly IServiceProvider _serviceProvider;
    private readonly IJobSettingsService _jobSettings;
    private readonly ILogger<MarketSnapshotsBackgroundService> _logger;

    public MarketSnapshotsBackgroundService(
        IServiceProvider serviceProvider,
        IJobSettingsService jobSettings,
        ILogger<MarketSnapshotsBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _jobSettings = jobSettings;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "MarketSnapshotsBackgroundService started. Daily run scheduled at {RunTime} Cairo time.", RunTime);

        // Startup catch-up: if an IIS idle recycle caused the 16:00 Cairo run to be missed today,
        // run once after a short warmup delay so snapshots stay current.
        await TryStartupCatchUpAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = ComputeDelayUntilNextRun();
            _logger.LogInformation(
                "Next market snapshots scrape scheduled in {Minutes} minutes (at {RunTime} Cairo time).",
                (int)delay.TotalMinutes, RunTime);

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            using (var checkScope = _serviceProvider.CreateScope())
            {
                var sectorDailyService = checkScope.ServiceProvider.GetRequiredService<Meezan.Application.Common.Interfaces.Repositories.Sectors.ISectorDailyService>();
                if (!await sectorDailyService.IsExternalSectorPullEnabledAsync(stoppingToken))
                {
                    _logger.LogInformation(
                        "MarketSnapshotsBackgroundService: external sector pull is disabled (EXTERNAL_SECTOR_PULL_ENABLED = false).");
                }
            }

            if (!_jobSettings.IsEnabled("MarketSnapshots"))
            {
                _logger.LogInformation(
                    "MarketSnapshotsBackgroundService: scheduled run skipped because MarketSnapshots job is disabled.");
                continue;
            }

            _logger.LogInformation("MarketSnapshotsBackgroundService: triggering daily snapshots refresh run.");
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var result = await mediator.Send(new RefreshMarketSnapshotsCommand(), stoppingToken);

                if (result.IsSuccess && result.Data is not null)
                {
                    _logger.LogInformation(
                        "Daily market snapshots refresh completed. Succeeded: {Succeeded}, Failed: {Failed}, Total: {Total}, Duration: {Duration}s",
                        result.Data.Succeeded, result.Data.Failed, result.Data.TotalTargets,
                        (int)result.Data.Duration.TotalSeconds);

                    var invalidator = scope.ServiceProvider.GetService<IMarketCacheInvalidator>();
                    if (invalidator is not null)
                        await invalidator.InvalidateMarketAsync(stoppingToken);
                }
                else
                {
                    _logger.LogWarning("Daily market snapshots refresh failed: {Error}", result.Message);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error in MarketSnapshotsBackgroundService daily run; will retry on next EGX trading day.");
            }
        }

        _logger.LogInformation("MarketSnapshotsBackgroundService stopped.");
    }

    private async Task TryStartupCatchUpAsync(CancellationToken stoppingToken)
    {
        try
        {
            var nowCairo = CairoTimeHelper.NowCairo();
            if (nowCairo.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday) return;
            if (nowCairo.TimeOfDay < RunTime.ToTimeSpan()) return;
            if (!_jobSettings.IsEnabled("MarketSnapshots")) return;

            await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var latestFetchedUtc = await db.MarketIndexSnapshots
                .AsNoTracking()
                .OrderByDescending(s => s.FetchedAt)
                .Select(s => (DateTime?)s.FetchedAt)
                .FirstOrDefaultAsync(stoppingToken);

            var todayCairo = CairoTimeHelper.TodayCairoDate();
            if (latestFetchedUtc.HasValue &&
                CairoTimeHelper.TodayCairoDate(latestFetchedUtc.Value) >= todayCairo)
            {
                return;
            }

            _logger.LogInformation("MarketSnapshotsBackgroundService: running missed-schedule startup catch-up.");
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var catchUpResult = await mediator.Send(new RefreshMarketSnapshotsCommand(), stoppingToken);
            if (catchUpResult.IsSuccess)
            {
                var invalidator = scope.ServiceProvider.GetService<IMarketCacheInvalidator>();
                if (invalidator is not null)
                    await invalidator.InvalidateMarketAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "MarketSnapshotsBackgroundService startup catch-up skipped due to error.");
        }
    }

    /// <summary>
    /// Computes how long to wait until the next 16:00 Cairo time on Sunday-Thursday.
    /// Friday and Saturday are skipped with no scrape attempt.
    /// </summary>
    public static TimeSpan ComputeDelayUntilNextRun(DateTime? fromUtc = null)
    {
        var nowUtc = fromUtc ?? DateTime.UtcNow;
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
