using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Interfaces.Storage;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Funds.Classification;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Meezan.Infrastructure.Funds.Sync;

public sealed class FundSyncService : IFundCatalogSyncService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<FundSyncService> _logger;
    private readonly IFundSyncProgressTracker _tracker;
    private readonly FundCatalogUpsertHelper _upsertHelper = new();
    private readonly FundPriceHistorySyncer _priceHistorySyncer = new();
    private readonly FundAnalysisSyncer _analysisSyncer = new();

    /// <summary>
    /// A crashed run must never block later runs: a "Running" log row is only
    /// honoured as a lock while it is younger than the lease.
    /// </summary>
    public const int RunLeaseMinutes = 30;

    public FundSyncService(
        IServiceProvider services,
        ILogger<FundSyncService> logger,
        IFundSyncProgressTracker tracker)
    {
        _services = services;
        _logger = logger;
        _tracker = tracker;
    }

    /// <summary>
    /// Expires any stale "Running" row first, then takes the lock.
    /// Returns false when another live run holds it.
    /// </summary>
    private Task<bool> TryAcquireRunAsync(
        IFundSyncLogRepository logRepo, string triggeredBy, string mode, CancellationToken ct)
        => new FundSyncRunLease(_logger).TryAcquireAsync(logRepo, triggeredBy, mode, DateTime.UtcNow, ct);

    public async Task<FundSyncLog> RunSyncAsync(string triggeredBy, CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var settingsRepo = scope.ServiceProvider.GetRequiredService<IFundSyncSettingsRepository>();
        var settings = await settingsRepo.GetAsync(cancellationToken);

        if (settings == null || !settings.IsEnabled)
        {
            throw new InvalidOperationException("Fund sync is disabled");
        }

        var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();

        // Overlap guard: lease-based so a crashed run cannot block future runs.
        if (settings.PreventOverlap && !await TryAcquireRunAsync(logRepo, triggeredBy, "Full", cancellationToken))
        {
            throw new InvalidOperationException(
                $"Another sync run is already in progress (lease {RunLeaseMinutes} min).");
        }

        var syncLog = logRepo.LastAdded!;
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);

        var startTime = DateTime.UtcNow;
        int updatedFunds = 0;
        int failedFunds = 0;
        int skippedFunds = 0;
        var details = new List<FundSyncLogDetail>();

        try
        {
            // Step 1: Fetch fund list
            var sndukClient = scope.ServiceProvider.GetRequiredService<ISndukFundClient>();
            var fundListResponse = await sndukClient.GetFundListAsync(cancellationToken);

            var sndukFunds = (fundListResponse?.Funds ?? [])
                .GroupBy(f => f.Id)
                .Select(g => g.First())
                .ToArray();
            if (sndukFunds.Length == 0)
            {
                throw new InvalidOperationException("No funds returned from SNDUK");
            }

            syncLog.TotalFunds = sndukFunds.Length;
            _logger.LogInformation("Fetched {Count} funds from SNDUK", sndukFunds.Length);
            _tracker.StartRun("Full", triggeredBy, sndukFunds.Length);

            // Step 2: Upsert funds
            var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
            var priceRepo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
            var analysisRepo = scope.ServiceProvider.GetRequiredService<IFundAnalysisRepository>();
            var similarRepo = scope.ServiceProvider.GetRequiredService<IFundSimilarRepository>();
            var categoryRepo = scope.ServiceProvider.GetRequiredService<IFundCategoryRepository>();
            var overrideRepo = scope.ServiceProvider.GetRequiredService<IFundCategoryOverrideRepository>();
            var detailRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogDetailRepository>();

            var categorySync = new FundAutoCategorySynchronizer(_logger);

            // Ensure the baseline auto-derived categories exist (never recreates
            // deleted ones, never renames existing ones).
            await categorySync.EnsureDefaultCategoriesAsync(categoryRepo, cancellationToken);
            await fundRepo.SaveChangesAsync(cancellationToken);

            int processedIndex = 0;
            foreach (var sndukFund in sndukFunds)
            {
                if (cancellationToken.IsCancellationRequested) break;
                processedIndex++;
                _tracker.UpdateProgress(processedIndex, updatedFunds, failedFunds, sndukFund.Code, "Syncing funds");

                var detail = new FundSyncLogDetail
                {
                    FundSyncLogId = syncLog.Id,
                    FundCode = sndukFund.Code,
                    AttemptedAt = DateTime.UtcNow
                };

                try
                {
                    var fund = await _upsertHelper.UpsertAsync(fundRepo, sndukFund, cancellationToken);
                    detail.FundId = fund.Id;

                    // Download logo if needed
                    if (!string.IsNullOrWhiteSpace(sndukFund.LogoUrl) && string.IsNullOrWhiteSpace(fund.LocalLogoPath))
                    {
                        await DownloadLogoAsync(fund, sndukFund.LogoUrl!, cancellationToken);
                        fundRepo.Update(fund);
                    }

                    // Step 3: Fetch and store price history
                    await _priceHistorySyncer.SyncAsync(fund, priceRepo, sndukClient, settings.RequestDelaySeconds, cancellationToken);

                    // Step 4: Fetch and store analysis
                    await _analysisSyncer.SyncAsync(fund, analysisRepo, sndukClient, cancellationToken);

                    // Step 5: Fetch and store similar funds
                    await SyncSimilarFundsAsync(fund, similarRepo, fundRepo, sndukClient, settings.RequestDelaySeconds, cancellationToken);

                    // Step 6: Auto-derive categories
                    await categorySync.AutoDeriveCategoriesAsync(fund, categoryRepo, overrideRepo, cancellationToken);

                    // Step 7: Classification tree (manual assignments preserved; auto recalculated)
                    try
                    {
                        var classification = scope.ServiceProvider.GetRequiredService<IFundClassificationService>();
                        await classification.SyncFundClassificationAsync(fund.Id, cancellationToken);
                    }
                    catch (Exception cex)
                    {
                        _logger.LogWarning(cex, "Classification sync skipped for fund {Code}", sndukFund.Code);
                    }

                    updatedFunds++;
                    detail.Status = FundSyncDetailStatus.Success;
                    _logger.LogDebug("Successfully synced fund {Code}", sndukFund.Code);
                }
                catch (Exception ex)
                {
                    failedFunds++;
                    detail.Status = FundSyncDetailStatus.Failed;
                    detail.ErrorMessage = ex.Message;
                    _logger.LogError(ex, "Failed to sync fund {Code}", sndukFund.Code);
                }
                finally
                {
                    details.Add(detail);
                    _tracker.UpdateProgress(processedIndex, updatedFunds, failedFunds, sndukFund.Code, "Syncing funds");

                    // Delay between requests
                    if (settings.RequestDelaySeconds > 0)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(settings.RequestDelaySeconds), cancellationToken);
                    }
                }
            }

            // Save all details
            if (details.Any())
            {
                await detailRepo.AddRangeAsync(details, cancellationToken);
            }

            syncLog.UpdatedFunds = updatedFunds;
            syncLog.FailedFunds = failedFunds;
            syncLog.SkippedFunds = skippedFunds;
            syncLog.Status = failedFunds > 0 ? FundSyncStatus.Partial : FundSyncStatus.Success;
            syncLog.FinishedAt = DateTime.UtcNow;
            syncLog.DurationSeconds = (int)(DateTime.UtcNow - startTime).TotalSeconds;

            if (failedFunds > 0)
            {
                syncLog.ErrorSummary = $"{failedFunds} fund(s) failed to sync";
            }

            logRepo.Update(syncLog);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Fund sync completed: {Updated} updated, {Failed} failed, duration: {Duration}s",
                updatedFunds, failedFunds, syncLog.DurationSeconds);
            _tracker.SetCompleted($"Ø§ÙƒØªÙ…Ù„Øª Ø§Ù„Ù…Ø²Ø§Ù…Ù†Ø©: {updatedFunds} ØªÙ… ØªØ­Ø¯ÙŠØ«Ù‡Ø§ØŒ {failedFunds} ÙØ´Ù„Øª");

            return syncLog;
        }
        catch (Exception ex)
        {
            syncLog.Status = FundSyncStatus.Failed;
            syncLog.FinishedAt = DateTime.UtcNow;
            syncLog.DurationSeconds = (int)(DateTime.UtcNow - startTime).TotalSeconds;
            syncLog.ErrorSummary = ex.Message;

            logRepo.Update(syncLog);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);

            _logger.LogError(ex, "Fund sync failed");
            _tracker.SetFailed(ex.Message);
            throw;
        }
    }

    private async Task SyncSimilarFundsAsync(Fund fund, IFundSimilarRepository similarRepo, IFundRepository fundRepo, ISndukFundClient sndukClient, int delaySeconds, CancellationToken cancellationToken)
    {
        var response = await sndukClient.GetFundCompetingAsync(fund.SndukId, cancellationToken);

        if (response != null)
        {
            var competingFunds = response.Funds ?? [];

            // Clear existing similar funds
            similarRepo.ClearByFundId(fund.Id);

            // Add new similar funds
            var similars = new List<FundSimilar>();
            foreach (var competing in competingFunds)
            {
                // Reuse the same-scope fundRepo â€” avoids creating unmanaged IServiceScope instances
                var similarFund = await fundRepo.GetBySndukIdAsync(competing.Id, cancellationToken);
                if (similarFund != null)
                {
                    similars.Add(new FundSimilar
                    {
                        FundId = fund.Id,
                        SimilarFundId = similarFund.Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            if (similars.Any())
            {
                await similarRepo.AddRangeAsync(similars, cancellationToken);
            }
        }
    }


    private Task DownloadLogoAsync(Fund fund, string logoUrl, CancellationToken cancellationToken)
        => new FundLogoBackfillService(_services, _logger).DownloadLogoAsync(fund, logoUrl, cancellationToken);

    public Task<CheckNewFundsResultDto> CheckNewFundsAsync(string triggeredBy, CancellationToken cancellationToken = default)
    {
        var discovery = _services.GetService<NewFundsDiscoveryService>()
            ?? new NewFundsDiscoveryService(
                _services,
                NullLogger<NewFundsDiscoveryService>.Instance,
                _upsertHelper,
                _priceHistorySyncer,
                _analysisSyncer);

        return discovery.CheckNewFundsAsync(triggeredBy, SyncSimilarFundsAsync, cancellationToken);
    }
}
