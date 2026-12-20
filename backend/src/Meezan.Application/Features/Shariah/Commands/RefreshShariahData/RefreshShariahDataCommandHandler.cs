using MediatR;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Shariah.Commands.RefreshShariahData.Helpers;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Meezan.Application.Features.Shariah.Commands.RefreshShariahData;

public class RefreshShariahDataCommandHandler : IRequestHandler<RefreshShariahDataCommand, ApiResponse<RefreshShariahDataResult>>
{
    private readonly IShariahSourceClient _sourceClient;
    private readonly IStockRepository _stockRepository;
    private readonly IShariahComplianceRepository _complianceRepository;
    private readonly IShariahSourceOpinionRepository _opinionRepository;
    private readonly IStockShariahMetricsRepository _metricsRepository;
    private readonly IShariahRefreshLogRepository _logRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RefreshShariahDataCommandHandler> _logger;

    public RefreshShariahDataCommandHandler(
        IShariahSourceClient sourceClient,
        IStockRepository stockRepository,
        IShariahComplianceRepository complianceRepository,
        IShariahSourceOpinionRepository opinionRepository,
        IStockShariahMetricsRepository metricsRepository,
        IShariahRefreshLogRepository logRepository,
        IUnitOfWork unitOfWork,
        ILogger<RefreshShariahDataCommandHandler> logger)
    {
        _sourceClient = sourceClient;
        _stockRepository = stockRepository;
        _complianceRepository = complianceRepository;
        _opinionRepository = opinionRepository;
        _metricsRepository = metricsRepository;
        _logRepository = logRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<RefreshShariahDataResult>> Handle(RefreshShariahDataCommand request, CancellationToken cancellationToken)
    {
        List<ExternalStockMergedDto> externalData;
        try
        {
            externalData = await _sourceClient.FetchMergedStocksAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // Log run failure gracefully
            var failLog = new ShariahRefreshLog
            {
                RunAt = DateTime.UtcNow,
                TriggeredBy = request.TriggeredBy,
                PctUpdatedCount = 0,
                SkippedNoValueCount = 0,
                SkippedNotFoundCount = 0,
                StocksFullyRefreshedCount = 0
            };
            await _logRepository.AddAsync(failLog, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ApiResponse<RefreshShariahDataResult>.Success(new RefreshShariahDataResult(false, $"Failed to fetch external shariah data: {ex.Message}", 0, 0, 0, 0));
        }

        int pctUpdatedCount = 0;
        int skippedNoValueCount = 0;
        int skippedNotFoundCount = 0;
        int stocksFullyRefreshedCount = 0;
        var now = DateTime.UtcNow;

        // Deduplicate external data by normalized symbol so duplicate items in feed don't conflict
        var distinctItems = externalData
            .Where(item => !string.IsNullOrWhiteSpace(item.Symbol))
            .GroupBy(item => item.Symbol!.Trim().ToUpperInvariant())
            .Select(g => g.Last())
            .ToList();

        foreach (var item in distinctItems)
        {
            var symbol = item.Symbol!.Trim().ToUpperInvariant();

            try
            {
                // 1. Find or create Stock
                var stock = await _stockRepository.GetBySymbolCodeAsync(symbol, cancellationToken);
                if (stock == null)
                {
                    stock = new Stock
                    {
                        Ticker = symbol,
                        // Only set names when the external source has real data.
                        // Leave null if the external name is empty — real names come from index upload.
                        NameAr = !string.IsNullOrWhiteSpace(item.NameAr) ? item.NameAr : null,
                        NameEn = !string.IsNullOrWhiteSpace(item.NameEn) ? item.NameEn : null,
                        CreatedAt = now,
                        UpdatedAt = now
                    };
                    await _stockRepository.AddAsync(stock, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    // Backfill names when missing or still holding the old symbol-code placeholder.
                    bool modified = false;
                    bool nameArMissing = string.IsNullOrWhiteSpace(stock.NameAr) || stock.NameAr == stock.Ticker;
                    bool nameEnMissing = string.IsNullOrWhiteSpace(stock.NameEn) || stock.NameEn == stock.Ticker;

                    if (nameArMissing && !string.IsNullOrWhiteSpace(item.NameAr))
                    {
                        stock.NameAr = item.NameAr;
                        modified = true;
                    }
                    if (nameEnMissing && !string.IsNullOrWhiteSpace(item.NameEn))
                    {
                        stock.NameEn = item.NameEn;
                        modified = true;
                    }
                    if (modified)
                    {
                        await _stockRepository.UpdateAsync(stock, cancellationToken);
                    }
                }

                // ---------------------------------------------------------------
                // Part B — Skip rules (evaluated before any write)
                // ---------------------------------------------------------------
                // Rule 1: Stock has its own internal Sharia board / committee.
                //   The board's own ruling is the authoritative verdict.  We must
                //   not overwrite it with scraped external data.
                var existingCompliance = await _complianceRepository.GetByStockIdAsync(stock.Id, cancellationToken);
                if (existingCompliance?.HasShariahBoard == true)
                {
                    _logger.LogInformation(
                        "[ShariahRefresh] Skipping {Symbol}: skipped: internal sharia board",
                        symbol);
                    skippedNoValueCount++;
                    continue;
                }

                // Rule 2: Stock's core activity is prohibited.
                //   Prohibited-activity stocks never pass the activity gate, so
                //   fetching or overwriting their financial ratios is meaningless.
                //   We skip the rest of the loop but leave the stored Non-Compliant
                //   verdict intact.
                // NOTE: Use effective value (override wins over feed) for the activity gate check.
                var existingMetrics = await _metricsRepository.GetByStockIdAsync(stock.Id, cancellationToken);
                var effectiveActivityCompliantForSkip = existingMetrics?.EffectiveCoreActivityCompliant ?? true;
                if (effectiveActivityCompliantForSkip == false)
                {
                    _logger.LogInformation(
                        "[ShariahRefresh] Skipping {Symbol}: skipped: prohibited activity",
                        symbol);
                    skippedNoValueCount++;
                    continue;
                }

                // 2. Upsert StockShariahMetrics (overwrite feed values, but preserve manual overrides)
                // Re-use the row we may have already fetched above to avoid a
                // redundant DB round-trip.
                var metrics = existingMetrics
                    ?? await _metricsRepository.GetByStockIdAsync(stock.Id, cancellationToken);
                // Snapshot effective ratios BEFORE the feed update so the pull can
                // recompute the stored verdict ONLY for stocks whose ratios changed.
                decimal? oldEffRevenue = metrics?.EffectiveHaramRevenuePercentage ?? metrics?.SpHaramEarningPercentage;
                decimal? oldEffDebt = metrics?.EffectiveLoansPercentage;
                bool? oldEffActivity = metrics?.EffectiveCoreActivityCompliant;
                if (metrics == null)
                {
                    metrics = ShariahMetricsApplier.CreateMetrics(stock.Id, item, now);
                    await _metricsRepository.AddAsync(metrics, cancellationToken);
                }
                else
                {
                    ShariahMetricsApplier.ApplyFeedValuesPreservingOverrides(metrics, item, now);
                    _metricsRepository.Update(metrics);
                }

                // 3. Upsert ShariahSourceOpinions (overwrite/replace for each source key)
                // FaisalBank and Osoul are deliberately NOT written here: since the manual
                // import (ImportFaisalOsoulOpinionsCommand) their published PDF reports are the
                // only source of truth, so this scraper must never touch those two SourceKeys.
                // Their "no opinion" state comes from having no row, exactly like every board.
                var existingOpinions = await _opinionRepository.GetByStockIdAsync(stock.Id, cancellationToken);
                var oldVotes = ShariahOpinionUpserter.SnapshotNonHalalVotes(existingOpinions);
                var opinionsDict = existingOpinions.ToDictionary(o => o.SourceKey);

                await ShariahOpinionUpserter.UpdateOrAddOpinionAsync(_opinionRepository, opinionsDict, stock.Id, ShariahSourceKey.HalalBourse, item.HalalBourse, now, cancellationToken);
                await ShariahOpinionUpserter.UpdateOrAddOpinionAsync(_opinionRepository, opinionsDict, stock.Id, ShariahSourceKey.Musaffa, item.Musaffa, now, cancellationToken);
                await ShariahOpinionUpserter.UpdateOrAddOpinionAsync(_opinionRepository, opinionsDict, stock.Id, ShariahSourceKey.Kashif, item.Kashif, now, cancellationToken);
                await ShariahOpinionUpserter.UpdateOrAddOpinionAsync(_opinionRepository, opinionsDict, stock.Id, ShariahSourceKey.HalalInvest, item.HalalInvest, now, cancellationToken);
                await ShariahOpinionUpserter.UpdateOrAddOpinionAsync(_opinionRepository, opinionsDict, stock.Id, ShariahSourceKey.Thndr, item.Thndr, now, cancellationToken);

                // 4. Update stored verdicts via the ONE shared service.
                var compliance = existingCompliance
                    ?? await _complianceRepository.GetByStockIdAsync(stock.Id, cancellationToken);
                decimal? newEffRevenue = metrics.EffectiveHaramRevenuePercentage ?? metrics.SpHaramEarningPercentage;
                decimal? newEffDebt = metrics.EffectiveLoansPercentage;
                bool? newEffActivity = metrics.EffectiveCoreActivityCompliant;
                bool ratiosChanged = Common.Services.Shariah.ShariahVerdictService.HalalInputsChanged(
                    oldEffRevenue, oldEffDebt, oldEffActivity, newEffRevenue, newEffDebt, newEffActivity);
                var newVotes = ShariahOpinionUpserter.SnapshotNonHalalVotes(opinionsDict.Values);
                bool opinionsChanged = Common.Services.Shariah.ShariahVerdictService.OpinionInputsChanged(oldVotes, newVotes);

                var (deltaPctUpdated, deltaSkippedNoValue, deltaSkippedNotFound) =
                    await ShariahStockVerdictUpdater.ApplyAsync(
                        _complianceRepository,
                        _stockRepository,
                        compliance,
                        stock.Id,
                        symbol,
                        item.SpHaramEarningPercentage,
                        newEffRevenue,
                        newEffDebt,
                        newEffActivity,
                        ratiosChanged,
                        opinionsChanged,
                        opinionsDict.Values.ToList(),
                        now,
                        _logger,
                        cancellationToken);

                pctUpdatedCount += deltaPctUpdated;
                skippedNoValueCount += deltaSkippedNoValue;
                skippedNotFoundCount += deltaSkippedNotFound;

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                stocksFullyRefreshedCount++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update shariah data for stock {Symbol}: {Message}", symbol, ex.Message);
            }
        }

        var log = new ShariahRefreshLog
        {
            RunAt = now,
            TriggeredBy = request.TriggeredBy,
            PctUpdatedCount = pctUpdatedCount,
            SkippedNoValueCount = skippedNoValueCount,
            SkippedNotFoundCount = skippedNotFoundCount,
            StocksFullyRefreshedCount = stocksFullyRefreshedCount
        };
        await _logRepository.AddAsync(log, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<RefreshShariahDataResult>.Success(new RefreshShariahDataResult(
            true,
            "Shariah data refreshed successfully",
            pctUpdatedCount,
            skippedNoValueCount,
            skippedNotFoundCount,
            stocksFullyRefreshedCount));
    }
}
