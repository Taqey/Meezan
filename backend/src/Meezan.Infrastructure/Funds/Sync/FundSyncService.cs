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

namespace Meezan.Infrastructure.Funds.Sync;

public sealed class FundSyncService : IFundCatalogSyncService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<FundSyncService> _logger;
    private readonly IFundSyncProgressTracker _tracker;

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
                    var fund = await UpsertFundAsync(fundRepo, sndukFund, cancellationToken);
                    detail.FundId = fund.Id;

                    // Download logo if needed
                    if (!string.IsNullOrWhiteSpace(sndukFund.LogoUrl) && string.IsNullOrWhiteSpace(fund.LocalLogoPath))
                    {
                        await DownloadLogoAsync(fund, sndukFund.LogoUrl!, cancellationToken);
                        fundRepo.Update(fund);
                    }

                    // Step 3: Fetch and store price history
                    await SyncPriceHistoryAsync(fund, priceRepo, sndukClient, settings.RequestDelaySeconds, cancellationToken);

                    // Step 4: Fetch and store analysis
                    await SyncAnalysisAsync(fund, analysisRepo, sndukClient, settings.RequestDelaySeconds, cancellationToken);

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

    private async Task<Fund> UpsertFundAsync(IFundRepository fundRepo, SndukFundDto dto, CancellationToken cancellationToken)
    {
        var existing = await fundRepo.GetBySndukIdAsync(dto.Id, cancellationToken);

        var fund = existing ?? new Fund
        {
            SndukId = dto.Id,
            CreatedAt = DateTime.UtcNow
        };

        // Update fields
        fund.PublicId = dto.PublicId;
        fund.Slug = dto.CustomSlug ?? dto.Slug ?? string.Empty;
        if (existing == null || !fund.IsNameManuallyEdited)
        {
            fund.NameAr = dto.Name;
            if (existing == null || string.IsNullOrWhiteSpace(fund.DisplayName))
            {
                fund.DisplayName = dto.Name;
            }
        }
        fund.NameEn = dto.NameEn ?? string.Empty;
        fund.Code = dto.Code;
        fund.Type = ParseFundType(dto.Type);
        fund.TypeNameAr = dto.TypeNameAr ?? string.Empty;
        fund.TypeNameEn = dto.TypeNameEn ?? string.Empty;
        fund.RiskLevel = ParseRiskLevel(dto.RiskLevel);
        fund.IsIslamic = dto.IsIslamic ?? false;
        fund.IsFeatured = dto.IsFeatured ?? false;
        fund.IsActive = dto.IsActive ?? true;
        fund.CurrentPrice = ParseDecimal(dto.CurrentPrice);
        fund.DailyChange = ParseDecimal(dto.DailyChange);
        fund.Return1M = ParseDecimal(dto.Returns?.M1);
        fund.Return3M = ParseDecimal(dto.Returns?.M3);
        fund.Return6M = ParseDecimal(dto.Returns?.M6);
        fund.Return1Y = ParseDecimal(dto.Returns?.Y1);
        fund.Return3Y = ParseDecimal(dto.Returns?.Y3);
        fund.TotalScore = ParseDecimal(dto.TotalScore);
        fund.Aum = ParseDecimal(dto.Aum);
        fund.ManagementFee = ParseDecimal(dto.ManagementFee);
        fund.MinimumInvestment = dto.MinimumInvestment ?? string.Empty;
        fund.Currency = dto.Currency ?? "EGP";
        fund.AssetManagerId = dto.AssetManagerId;
        fund.AssetManagerName = dto.AssetManagerName ?? string.Empty;
        fund.AssetManagerNameEn = dto.AssetManagerNameEn ?? string.Empty;
        fund.AssetManagerCode = dto.AssetManagerCode ?? string.Empty;
        fund.LogoUrl = dto.LogoUrl ?? string.Empty;
        if (existing == null || !fund.IsDescriptionManuallyEdited)
        {
            fund.DescriptionAr = dto.Description ?? string.Empty;
        }
        fund.DescriptionEn = dto.DescriptionEn ?? string.Empty;
        fund.InvestmentStrategy = dto.InvestmentStrategy ?? string.Empty;
        fund.InceptionDate = ParseDateTime(dto.InceptionDate);
        fund.ProspectusUrl = dto.ProspectusUrl ?? string.Empty;
        fund.SndukCreatedAt = ParseDateTime(dto.CreatedAt) ?? DateTime.UtcNow;
        fund.SndukUpdatedAt = ParseDateTime(dto.UpdatedAt) ?? DateTime.UtcNow;
        fund.LastSyncedAt = DateTime.UtcNow;
        fund.UpdatedAt = DateTime.UtcNow;

        if (existing == null)
        {
            await fundRepo.AddAsync(fund, cancellationToken);
        }
        else
        {
            fundRepo.Update(fund);
        }

        await fundRepo.SaveChangesAsync(cancellationToken);
        return fund;
    }

    private async Task SyncPriceHistoryAsync(Fund fund, IFundPriceHistoryRepository priceRepo, ISndukFundClient sndukClient, int delaySeconds, CancellationToken cancellationToken)
    {
        // Try to get longest available history first
        var timeframes = new[] { "3Y", "1Y", "6M", "3M", "1M" };

        for (var i = 0; i < timeframes.Length; i++)
        {
            var timeframe = timeframes[i];
            var response = await sndukClient.GetFundPerformanceAsync(fund.SndukId, timeframe, cancellationToken);

            if (response != null)
            {
                var data = response.Data ?? [];
                if (data.Length > 0)
                {
                    var allExistingDates = (await priceRepo.GetByFundIdAsync(fund.Id, cancellationToken))
                        .Select(p => p.Date.Date)
                        .ToHashSet();
                    var newPoints = new List<FundPriceHistory>();

                    foreach (var point in data)
                    {
                        if (!DateTime.TryParse(point.Date, out var date)) continue;
                        if (!decimal.TryParse(point.Price, out var price)) continue;
                        if (price <= 0) continue;
                        if (allExistingDates.Contains(date.Date)) continue;

                        newPoints.Add(new FundPriceHistory
                        {
                            FundId = fund.Id,
                            Date = date.Date,
                            Price = price,
                            Change = ParseDecimal(point.Change),
                            Performance = ParseDecimal(point.Performance),
                            CreatedAt = DateTime.UtcNow
                        });
                        allExistingDates.Add(date.Date);
                    }

                    if (newPoints.Any())
                    {
                        await priceRepo.AddRangeAsync(newPoints, cancellationToken);
                    }

                    // Also store summary if available
                    var summary = response.Summary;
                    if (summary != null)
                    {
                        // Could store summary in a separate table or update fund
                    }

                    break; // Successfully fetched one timeframe, no need to try others
                }
            }

            // Delay between timeframe attempts
            if (i < timeframes.Length - 1)
            {
                await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken);
            }
        }
    }

    private async Task SyncAnalysisAsync(Fund fund, IFundAnalysisRepository analysisRepo, ISndukFundClient sndukClient, int delaySeconds, CancellationToken cancellationToken)
    {
        var response = await sndukClient.GetFundAnalysisAsync(fund.SndukId, cancellationToken);

        if (response != null)
        {
            var existing = await analysisRepo.GetByFundIdAsync(fund.Id, cancellationToken);
            var analysis = existing ?? new FundAnalysis { FundId = fund.Id, CreatedAt = DateTime.UtcNow };

            var scores = response.Scores;
            var metrics = response.RawMetrics;
            var explanations = response.Explanations;

            // Scores: -1 means not available, store as null
            analysis.PerformanceScore = NormalizeScore(scores?.Performance);
            analysis.RiskScore = NormalizeScore(scores?.Risk);
            analysis.CostScore = NormalizeScore(scores?.Cost);
            analysis.StabilityScore = NormalizeScore(scores?.Stability);
            analysis.DiversificationScore = NormalizeScore(scores?.Diversification);
            analysis.TotalScore = NormalizeScore(scores?.Total);

            analysis.Cagr = metrics?.Cagr;
            analysis.Alpha = metrics?.Alpha;
            analysis.Volatility = metrics?.Volatility;
            analysis.Consistency = metrics?.Consistency;
            analysis.MaxDrawdown = metrics?.MaxDrawdown;
            analysis.SharpeRatio = metrics?.SharpeRatio;

            analysis.WeightsJson = response.Weights?.GetRawText() ?? string.Empty;

            analysis.PerformanceExplanationAr = string.Join(" ", explanations?.Performance?.Ar ?? []);
            analysis.PerformanceExplanationEn = string.Join(" ", explanations?.Performance?.En ?? []);
            analysis.RiskExplanationAr = string.Join(" ", explanations?.Risk?.Ar ?? []);
            analysis.RiskExplanationEn = string.Join(" ", explanations?.Risk?.En ?? []);
            analysis.CostExplanationAr = string.Join(" ", explanations?.Cost?.Ar ?? []);
            analysis.CostExplanationEn = string.Join(" ", explanations?.Cost?.En ?? []);
            analysis.StabilityExplanationAr = string.Join(" ", explanations?.Stability?.Ar ?? []);
            analysis.StabilityExplanationEn = string.Join(" ", explanations?.Stability?.En ?? []);
            analysis.DiversificationExplanationAr = string.Join(" ", explanations?.Diversification?.Ar ?? []);
            analysis.DiversificationExplanationEn = string.Join(" ", explanations?.Diversification?.En ?? []);

            if (DateTime.TryParse(response.CalculatedAt, out var calcAt))
                analysis.CalculatedAt = calcAt;
            else
                analysis.CalculatedAt = DateTime.UtcNow;

            analysis.UpdatedAt = DateTime.UtcNow;

            if (existing == null)
                await analysisRepo.AddAsync(analysis, cancellationToken);
            else
                analysisRepo.Update(analysis);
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


    private static FundType ParseFundType(string? type) => FundSyncParsers.ParseFundType(type);
    private static FundRiskLevel ParseRiskLevel(string? risk) => FundSyncParsers.ParseRiskLevel(risk);
    private static decimal? ParseDecimal(string? value) => FundSyncParsers.ParseDecimal(value);
    private static DateTime? ParseDateTime(string? value) => FundSyncParsers.ParseDateTime(value);
    private static decimal? NormalizeScore(decimal? score) => FundSyncParsers.NormalizeScore(score);

    private Task DownloadLogoAsync(Fund fund, string logoUrl, CancellationToken cancellationToken)
        => new FundLogoBackfillService(_services, _logger).DownloadLogoAsync(fund, logoUrl, cancellationToken);

    public async Task<CheckNewFundsResultDto> CheckNewFundsAsync(string triggeredBy, CancellationToken cancellationToken = default)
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
                    var fund = await UpsertFundAsync(fundRepo, sf, cancellationToken);

                    // Logo download
                    if (!string.IsNullOrWhiteSpace(sf.LogoUrl) && string.IsNullOrWhiteSpace(fund.LocalLogoPath))
                    {
                        await DownloadLogoAsync(fund, sf.LogoUrl, cancellationToken);
                        fundRepo.Update(fund);
                    }

                    // Price history
                    await SyncPriceHistoryAsync(fund, priceRepo, sndukClient, settings?.RequestDelaySeconds ?? 2, cancellationToken);

                    // Analysis
                    await SyncAnalysisAsync(fund, analysisRepo, sndukClient, settings?.RequestDelaySeconds ?? 2, cancellationToken);

                    // Similar funds
                    await SyncSimilarFundsAsync(fund, similarRepo, fundRepo, sndukClient, settings?.RequestDelaySeconds ?? 2, cancellationToken);

                    // Auto categories
                    await categorySync.AutoDeriveCategoriesAsync(fund, categoryRepo, overrideRepo, cancellationToken);

                    // Classification tree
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

        // Invalidate all fund caches if any new fund was added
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
