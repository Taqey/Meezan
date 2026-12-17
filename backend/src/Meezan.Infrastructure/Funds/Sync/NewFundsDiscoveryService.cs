using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.Funds.Classification;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Discovers and imports newly listed SNDUK funds without disturbing existing fund records.
/// </summary>
public sealed class NewFundsDiscoveryService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<NewFundsDiscoveryService> _logger;
    private readonly FundCatalogUpsertHelper _upsertHelper;
    private readonly FundPriceHistorySyncer _priceHistorySyncer;
    private readonly FundAnalysisSyncer _analysisSyncer;

    public NewFundsDiscoveryService(
        IServiceProvider services,
        ILogger<NewFundsDiscoveryService> logger,
        FundCatalogUpsertHelper upsertHelper,
        FundPriceHistorySyncer priceHistorySyncer,
        FundAnalysisSyncer analysisSyncer)
    {
        _services = services;
        _logger = logger;
        _upsertHelper = upsertHelper;
        _priceHistorySyncer = priceHistorySyncer;
        _analysisSyncer = analysisSyncer;
    }

    public async Task<CheckNewFundsResultDto> CheckNewFundsAsync(
        string triggeredBy,
        Func<Fund, IFundSimilarRepository, IFundRepository, ISndukFundClient, int, CancellationToken, Task> syncSimilarFunds,
        CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var settingsRepo = scope.ServiceProvider.GetRequiredService<IFundSyncSettingsRepository>();
        var settings = await settingsRepo.GetAsync(cancellationToken);
        var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();
        var detailRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogDetailRepository>();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var priceRepo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
        var analysisRepo = scope.ServiceProvider.GetRequiredService<IFundAnalysisRepository>();
        var similarRepo = scope.ServiceProvider.GetRequiredService<IFundSimilarRepository>();
        var categoryRepo = scope.ServiceProvider.GetRequiredService<IFundCategoryRepository>();
        var overrideRepo = scope.ServiceProvider.GetRequiredService<IFundCategoryOverrideRepository>();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var sndukClient = scope.ServiceProvider.GetRequiredService<ISndukFundClient>();

        var startUtc = DateTime.UtcNow;
        var syncLog = new FundSyncLog
        {
            TriggeredBy = triggeredBy,
            Mode = "NewFunds",
            Status = FundSyncStatus.Running,
            RunAt = startUtc
        };
        await logRepo.AddAsync(syncLog, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        var listResponse = await sndukClient.GetFundListAsync(cancellationToken);
        var sourceFunds = (listResponse?.Funds ?? [])
            .GroupBy(f => f.Id)
            .Select(g => g.First())
            .ToList();

        var existingFunds = await fundRepo.GetAllAsync(cancellationToken);
        var existingSndukIds = existingFunds.Select(f => f.SndukId).ToHashSet();
        var existingCodes = existingFunds.Select(f => f.Code.Trim().ToUpperInvariant()).ToHashSet();

        syncLog.TotalFunds = sourceFunds.Count;

        var newFundsToAdd = sourceFunds
            .Where(sf => !existingSndukIds.Contains(sf.Id) &&
                         (string.IsNullOrWhiteSpace(sf.Code) || !existingCodes.Contains(sf.Code.Trim().ToUpperInvariant())))
            .ToList();

        var addedNames = new List<string>();
        var failures = new List<string>();
        var details = new List<FundSyncLogDetail>();

        if (newFundsToAdd.Count > 0)
        {
            var categorySync = new FundAutoCategorySynchronizer(_logger);
            await categorySync.EnsureDefaultCategoriesAsync(categoryRepo, cancellationToken);
            await fundRepo.SaveChangesAsync(cancellationToken);

            foreach (var sf in newFundsToAdd)
            {
                if (cancellationToken.IsCancellationRequested) break;

                try
                {
                    var fund = await _upsertHelper.UpsertAsync(fundRepo, sf, cancellationToken);

                    if (!string.IsNullOrWhiteSpace(sf.LogoUrl) && string.IsNullOrWhiteSpace(fund.LocalLogoPath))
                    {
                        await new FundLogoBackfillService(_services, _logger).DownloadLogoAsync(fund, sf.LogoUrl, cancellationToken);
                        fundRepo.Update(fund);
                    }

                    var delay = settings?.RequestDelaySeconds ?? 2;
                    await _priceHistorySyncer.SyncAsync(fund, priceRepo, sndukClient, delay, cancellationToken);
                    await _analysisSyncer.SyncAsync(fund, analysisRepo, sndukClient, cancellationToken);
                    await syncSimilarFunds(fund, similarRepo, fundRepo, sndukClient, delay, cancellationToken);
                    await categorySync.AutoDeriveCategoriesAsync(fund, categoryRepo, overrideRepo, cancellationToken);

                    try
                    {
                        var classification = scope.ServiceProvider.GetRequiredService<IFundClassificationService>();
                        await classification.SyncFundClassificationAsync(fund.Id, cancellationToken);
                    }
                    catch (Exception cex)
                    {
                        _logger.LogWarning(cex, "Classification sync skipped for new fund {Code}", sf.Code);
                    }

                    addedNames.Add(fund.NameAr);
                    details.Add(new FundSyncLogDetail
                    {
                        FundSyncLogId = syncLog.Id,
                        FundId = fund.Id,
                        FundCode = fund.Code,
                        Status = FundSyncDetailStatus.Success,
                        ErrorMessage = "New fund added successfully",
                        AttemptedAt = DateTime.UtcNow
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to add new fund {Code}", sf.Code);
                    failures.Add($"{sf.Code}: {ex.Message}");
                    details.Add(new FundSyncLogDetail
                    {
                        FundSyncLogId = syncLog.Id,
                        FundCode = sf.Code,
                        Status = FundSyncDetailStatus.Failed,
                        ErrorMessage = ex.Message,
                        AttemptedAt = DateTime.UtcNow
                    });
                }

                if (settings?.RequestDelaySeconds > 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(settings.RequestDelaySeconds), cancellationToken);
                }
            }
        }

        var endUtc = DateTime.UtcNow;
        syncLog.FinishedAt = endUtc;
        syncLog.DurationSeconds = (int)Math.Max(0, (endUtc - startUtc).TotalSeconds);
        syncLog.UpdatedFunds = addedNames.Count;
        syncLog.FailedFunds = failures.Count;
        syncLog.SkippedFunds = sourceFunds.Count - newFundsToAdd.Count;
        syncLog.Status = failures.Count > 0 ? FundSyncStatus.Partial : FundSyncStatus.Success;
        syncLog.ErrorSummary = failures.Count > 0
            ? string.Join("; ", failures)
            : $"Added {addedNames.Count} new funds; skipped {syncLog.SkippedFunds} existing.";

        logRepo.Update(syncLog);
        if (details.Count > 0) await detailRepo.AddRangeAsync(details, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        if (addedNames.Count > 0)
        {
            var invalidator = scope.ServiceProvider.GetService<IFundPriceCacheInvalidator>();
            if (invalidator != null)
            {
                await invalidator.InvalidateAllFundCachesAsync(cancellationToken);
            }
        }

        return new CheckNewFundsResultDto(
            TotalSourceFunds: sourceFunds.Count,
            TotalDbFunds: existingFunds.Count,
            ExistingSkippedCount: sourceFunds.Count - newFundsToAdd.Count,
            NewFundsFoundCount: addedNames.Count,
            NewFundNames: addedNames,
            Failures: failures);
    }
}
