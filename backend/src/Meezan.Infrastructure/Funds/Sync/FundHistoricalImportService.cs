using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Sync;

public sealed class FundHistoricalImportService : IFundHistoricalImportService
{
    private readonly IServiceProvider _services;
    private readonly ILogger _logger;

    public FundHistoricalImportService(IServiceProvider services, ILogger<FundHistoricalImportService> logger)
    {
        _services = services;
        _logger = logger;
    }

    internal FundHistoricalImportService(IServiceProvider services, ILogger logger)
    {
        _services = services;
        _logger = logger;
    }

    public async Task<HistoricalDataPreviewResultDto> PreviewHistoricalDataAsync(int? fundId = null, CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var priceRepo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
        var sndukClient = scope.ServiceProvider.GetRequiredService<ISndukFundClient>();

        var allFunds = await fundRepo.GetAllAsync(cancellationToken);
        if (fundId.HasValue)
        {
            allFunds = allFunds.Where(f => f.Id == fundId.Value).ToList();
        }

        var fundItems = new List<HistoricalDataPreviewFundItemDto>();
        int totalMissing = 0;
        int totalDiff = 0;
        int fundsWithGaps = 0;

        foreach (var fund in allFunds)
        {
            if (cancellationToken.IsCancellationRequested) break;
            if (fund.SndukId <= 0) continue;

            var perf = await sndukClient.GetFundPerformanceAsync(fund.SndukId, "ALL", cancellationToken);
            if (perf?.Data == null || perf.Data.Length == 0)
            {
                perf = await sndukClient.GetFundPerformanceAsync(fund.SndukId, "3Y", cancellationToken);
            }

            var srcData = perf?.Data ?? [];
            var myHistory = await priceRepo.GetByFundIdAsync(fund.Id, cancellationToken);
            var myHistoryByDate = myHistory.ToDictionary(p => p.Date.ToString("yyyy-MM-dd"), p => p.Price);

            int matching = 0;
            var missingDates = new List<string>();
            var diffPoints = new List<HistoricalDataDiffPointDto>();

            foreach (var pt in srcData)
            {
                if (!DateTime.TryParse(pt.Date, out var ptDate)) continue;
                var d = ptDate.Date;
                if (d.DayOfWeek == DayOfWeek.Friday || d.DayOfWeek == DayOfWeek.Saturday) continue;
                var dateStr = d.ToString("yyyy-MM-dd");

                if (!decimal.TryParse(pt.Price, out var srcPrice) || srcPrice <= 0) continue;

                if (myHistoryByDate.TryGetValue(dateStr, out var myPrice))
                {
                    if (Math.Abs(myPrice - srcPrice) < 0.0001m)
                    {
                        matching++;
                    }
                    else
                    {
                        var diffPct = myPrice != 0 ? Math.Round(((srcPrice - myPrice) / myPrice) * 100m, 2) : 0m;
                        diffPoints.Add(new HistoricalDataDiffPointDto(dateStr, myPrice, srcPrice, diffPct));
                    }
                }
                else
                {
                    missingDates.Add(dateStr);
                }
            }

            if (missingDates.Count > 0 || diffPoints.Count > 0) fundsWithGaps++;
            totalMissing += missingDates.Count;
            totalDiff += diffPoints.Count;

            fundItems.Add(new HistoricalDataPreviewFundItemDto(
                FundId: fund.Id,
                FundCode: fund.Code,
                FundNameAr: fund.NameAr,
                SndukId: fund.SndukId,
                SourcePointsCount: srcData.Length,
                MyPointsCount: myHistory.Count,
                MatchingCount: matching,
                MissingCount: missingDates.Count,
                DifferentCount: diffPoints.Count,
                MissingDates: missingDates,
                DifferentPoints: diffPoints));

            if (allFunds.Count > 1) await Task.Delay(300, cancellationToken);
        }

        return new HistoricalDataPreviewResultDto(
            TotalFundsInspected: allFunds.Count,
            FundsWithGaps: fundsWithGaps,
            TotalMissingPoints: totalMissing,
            TotalDifferentPoints: totalDiff,
            Funds: fundItems);
    }

    public async Task<HistoricalDataCommitResultDto> CommitHistoricalDataAsync(
        int? fundId = null,
        bool overwriteDifferent = false,
        CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var priceRepo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
        var sndukClient = scope.ServiceProvider.GetRequiredService<ISndukFundClient>();
        var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();
        var detailRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogDetailRepository>();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var allFunds = await fundRepo.GetAllAsync(cancellationToken);
        if (fundId.HasValue) allFunds = allFunds.Where(f => f.Id == fundId.Value).ToList();

        var startUtc = DateTime.UtcNow;
        var syncLog = new FundSyncLog
        {
            TriggeredBy = "Admin",
            Mode = "Historical",
            Status = FundSyncStatus.Running,
            TotalFunds = allFunds.Count,
            RunAt = startUtc
        };
        await logRepo.AddAsync(syncLog, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        int totalInserted = 0;
        int totalOverwritten = 0;
        var fundResults = new List<HistoricalDataCommitFundResultDto>();
        var details = new List<FundSyncLogDetail>();

        foreach (var fund in allFunds)
        {
            if (cancellationToken.IsCancellationRequested) break;
            if (fund.SndukId <= 0) continue;

            int fundInserted = 0;
            int fundOverwritten = 0;

            try
            {
                var perf = await sndukClient.GetFundPerformanceAsync(fund.SndukId, "ALL", cancellationToken);
                if (perf?.Data == null || perf.Data.Length == 0)
                {
                    perf = await sndukClient.GetFundPerformanceAsync(fund.SndukId, "3Y", cancellationToken);
                }

                var srcData = perf?.Data ?? [];
                var myHistory = await priceRepo.GetByFundIdAsync(fund.Id, cancellationToken);
                var myHistoryByDate = myHistory.ToDictionary(p => p.Date.Date, p => p);

                var toInsert = new List<FundPriceHistory>();
                var toUpdate = new List<FundPriceHistory>();

                foreach (var pt in srcData)
                {
                    if (!DateTime.TryParse(pt.Date, out var ptDate)) continue;
                    var d = ptDate.Date;
                    if (d.DayOfWeek == DayOfWeek.Friday || d.DayOfWeek == DayOfWeek.Saturday) continue;
                    if (!decimal.TryParse(pt.Price, out var srcPrice) || srcPrice <= 0) continue;

                    if (myHistoryByDate.TryGetValue(d, out var existingRow))
                    {
                        if (overwriteDifferent && Math.Abs(existingRow.Price - srcPrice) >= 0.0001m)
                        {
                            existingRow.Price = srcPrice;
                            existingRow.Change = FundSyncParsers.ParseDecimal(pt.Change);
                            existingRow.Performance = FundSyncParsers.ParseDecimal(pt.Performance);
                            toUpdate.Add(existingRow);
                            fundOverwritten++;
                        }
                    }
                    else
                    {
                        var created = new FundPriceHistory
                        {
                            FundId = fund.Id,
                            Date = d,
                            Price = srcPrice,
                            Change = FundSyncParsers.ParseDecimal(pt.Change),
                            Performance = FundSyncParsers.ParseDecimal(pt.Performance),
                            CreatedAt = DateTime.UtcNow
                        };
                        toInsert.Add(created);
                        fundInserted++;
                        myHistoryByDate[d] = created;
                    }
                }

                if (toInsert.Count > 0) await priceRepo.AddRangeAsync(toInsert, cancellationToken);
                if (toUpdate.Count > 0) priceRepo.UpdateRange(toUpdate);
                if (toInsert.Count > 0 || toUpdate.Count > 0) await uow.SaveChangesAsync(cancellationToken);

                totalInserted += fundInserted;
                totalOverwritten += fundOverwritten;

                details.Add(new FundSyncLogDetail
                {
                    FundSyncLogId = syncLog.Id,
                    FundId = fund.Id,
                    FundCode = fund.Code,
                    Status = FundSyncDetailStatus.Success,
                    ErrorMessage = $"Inserted={fundInserted}, Overwritten={fundOverwritten}",
                    AttemptedAt = DateTime.UtcNow
                });

                fundResults.Add(new HistoricalDataCommitFundResultDto(fund.Id, fund.Code, fundInserted, fundOverwritten, true, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Historical commit failed for fund {Code}", fund.Code);
                details.Add(new FundSyncLogDetail
                {
                    FundSyncLogId = syncLog.Id,
                    FundId = fund.Id,
                    FundCode = fund.Code,
                    Status = FundSyncDetailStatus.Failed,
                    ErrorMessage = ex.Message,
                    AttemptedAt = DateTime.UtcNow
                });
                fundResults.Add(new HistoricalDataCommitFundResultDto(fund.Id, fund.Code, 0, 0, false, ex.Message));
            }

            if (allFunds.Count > 1) await Task.Delay(300, cancellationToken);
        }

        var endUtc = DateTime.UtcNow;
        syncLog.Status = fundResults.Any(r => !r.Success) ? FundSyncStatus.Partial : FundSyncStatus.Success;
        syncLog.FinishedAt = endUtc;
        syncLog.DurationSeconds = (int)Math.Max(0, (endUtc - startUtc).TotalSeconds);
        syncLog.UpdatedFunds = fundResults.Count(r => r.InsertedCount > 0 || r.OverwrittenCount > 0);
        syncLog.FailedFunds = fundResults.Count(r => !r.Success);
        syncLog.SkippedFunds = fundResults.Count(r => r.Success && r.InsertedCount == 0 && r.OverwrittenCount == 0);
        syncLog.ErrorSummary = $"Inserted={totalInserted}, Overwritten={totalOverwritten}";

        logRepo.Update(syncLog);
        if (details.Count > 0) await detailRepo.AddRangeAsync(details, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        var invalidator = scope.ServiceProvider.GetService<IFundPriceCacheInvalidator>();
        if (invalidator != null)
        {
            await invalidator.InvalidatePriceCacheAsync(cancellationToken);
        }

        return new HistoricalDataCommitResultDto(
            TotalFundsProcessed: fundResults.Count,
            TotalInsertedPoints: totalInserted,
            TotalOverwrittenPoints: totalOverwritten,
            Funds: fundResults);
    }
}
