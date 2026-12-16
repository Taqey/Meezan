using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Interfaces.Storage;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Services.Funds.Classification;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Services.Funds.Sync;

public partial class FundSyncService : IFundSyncService
{
    public async Task<FundSyncLog?> GetLatestRunAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();
        return await logRepo.GetLatestAsync(cancellationToken);
    }

    public async Task<FundPriceSyncResultDto> RunPriceSyncAsync(string triggeredBy, CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var settingsRepo = scope.ServiceProvider.GetRequiredService<IFundSyncSettingsRepository>();
        var settings = await settingsRepo.GetAsync(cancellationToken);

        if (settings == null || !settings.IsEnabled)
        {
            throw new InvalidOperationException("Fund sync is disabled");
        }

        var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();

        if (settings.PreventOverlap && !await TryAcquireRunAsync(logRepo, triggeredBy, "Prices", cancellationToken))
        {
            throw new InvalidOperationException(
                $"Another sync run is already in progress (lease {RunLeaseMinutes} min).");
        }

        var syncLog = logRepo.LastAdded!;
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);

        var startTime = DateTime.UtcNow;
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        int updatedFunds = 0;
        int failedFunds = 0;
        int newFundsDetected = 0;
        int missingFundsReported = 0;
        var details = new List<FundSyncLogDetail>();

        try
        {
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
            _logger.LogInformation("Price sync: Fetched {Count} funds from SNDUK", sndukFunds.Length);
            _tracker.StartRun("Prices", triggeredBy, sndukFunds.Length);

            var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
            var priceRepo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
            var detailRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogDetailRepository>();
            var allDbFunds = await fundRepo.GetAllAsync(cancellationToken);
            var dbFundsBySndukId = allDbFunds.ToDictionary(f => f.SndukId);
            var dbFundsByCode = allDbFunds.ToDictionary(f => f.Code.Trim().ToUpperInvariant());
            var matchedSndukIds = new HashSet<long>();

            // Hardening check: abort without any write if payload looks broken
            // (fewer than 50% of our funds found, or more than 50% null prices)
            int matchedFoundCount = 0;
            int nullPriceCount = 0;
            foreach (var sf in sndukFunds)
            {
                bool matched = dbFundsBySndukId.ContainsKey(sf.Id) ||
                    (!string.IsNullOrWhiteSpace(sf.Code) && dbFundsByCode.ContainsKey(sf.Code.Trim().ToUpperInvariant()));
                if (matched)
                {
                    matchedFoundCount++;
                }

                var p = ParseDecimal(sf.CurrentPrice);
                if (!p.HasValue || p.Value <= 0)
                {
                    nullPriceCount++;
                }
            }

            if (allDbFunds.Count > 0 && matchedFoundCount < (allDbFunds.Count / 2))
            {
                throw new InvalidOperationException(
                    $"Price sync payload broken: found only {matchedFoundCount}/{allDbFunds.Count} funds (<50%). Aborting sync with zero writes.");
            }

            if (sndukFunds.Length > 0 && nullPriceCount > (sndukFunds.Length / 2))
            {
                throw new InvalidOperationException(
                    $"Price sync payload broken: {nullPriceCount}/{sndukFunds.Length} funds have null/missing prices (>50%). Aborting sync with zero writes.");
            }

            var tz = Meezan.Infrastructure.Services.BackgroundServices.FundSyncBackgroundService.ResolveCairoTimeZone();
            var nowCairoDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;

            int processedIndex = 0;
            foreach (var sndukFund in sndukFunds)
            {
                if (cancellationToken.IsCancellationRequested) break;
                processedIndex++;
                _tracker.UpdateProgress(processedIndex, updatedFunds, failedFunds, sndukFund.Code, "Syncing prices");

                // Match with our DB
                Fund? existingFund = null;
                if (dbFundsBySndukId.TryGetValue(sndukFund.Id, out var fById))
                {
                    existingFund = fById;
                }
                else if (!string.IsNullOrWhiteSpace(sndukFund.Code) && dbFundsByCode.TryGetValue(sndukFund.Code.Trim().ToUpperInvariant(), out var fByCode))
                {
                    existingFund = fByCode;
                }

                if (existingFund == null)
                {
                    newFundsDetected++;
                    continue;
                }

                matchedSndukIds.Add(existingFund.SndukId);

                var detail = new FundSyncLogDetail
                {
                    FundSyncLogId = syncLog.Id,
                    FundId = existingFund.Id,
                    FundCode = existingFund.Code,
                    AttemptedAt = DateTime.UtcNow
                };

                try
                {
                    var price = ParseDecimal(sndukFund.CurrentPrice);
                    if (price.HasValue && price.Value > 0)
                    {
                        existingFund.CurrentPrice = price.Value;
                    }

                    if (sndukFund.DailyChange != null)
                    {
                        var dc = ParseDecimal(sndukFund.DailyChange);
                        if (dc.HasValue)
                        {
                            existingFund.DailyChange = dc.Value;
                        }
                    }

                    if (sndukFund.Returns != null)
                    {
                        var r1m = ParseDecimal(sndukFund.Returns.M1);
                        if (r1m.HasValue) existingFund.Return1M = r1m.Value;

                        var r3m = ParseDecimal(sndukFund.Returns.M3);
                        if (r3m.HasValue) existingFund.Return3M = r3m.Value;

                        var r6m = ParseDecimal(sndukFund.Returns.M6);
                        if (r6m.HasValue) existingFund.Return6M = r6m.Value;

                        var r1y = ParseDecimal(sndukFund.Returns.Y1);
                        if (r1y.HasValue) existingFund.Return1Y = r1y.Value;

                        var r3y = ParseDecimal(sndukFund.Returns.Y3);
                        if (r3y.HasValue) existingFund.Return3Y = r3y.Value;
                    }

                    existingFund.PricesUpdatedAt = DateTime.UtcNow;
                    fundRepo.Update(existingFund);


                    // Upsert today's point in FundPriceHistory using real source date
                    if (price.HasValue && price.Value > 0)
                    {
                        var parsedSourceDate = ParseDateTime(sndukFund.UpdatedAt)?.Date;
                        // If source has not updated today, we use the parsed real source date (or nowCairoDate only if no date found).
                        var pointDate = parsedSourceDate ?? nowCairoDate;
                        var existingPoint = await priceRepo.GetByFundIdAndDateAsync(existingFund.Id, pointDate, cancellationToken);
                        if (existingPoint == null)
                        {
                            await priceRepo.AddRangeAsync(new[]
                            {
                                new FundPriceHistory
                                {
                                    FundId = existingFund.Id,
                                    Date = pointDate,
                                    Price = price.Value,
                                    Change = existingFund.DailyChange,
                                    CreatedAt = DateTime.UtcNow
                                }
                            }, cancellationToken);
                        }
                        else
                        {
                            existingPoint.Price = price.Value;
                            existingPoint.Change = existingFund.DailyChange;
                            priceRepo.UpdateRange(new[] { existingPoint });
                        }

                        // Auto-heal: Request last ~14 days (1M) and insert missing dates (insert-only)
                        try
                        {
                            var healPerf = await sndukClient.GetFundPerformanceAsync(existingFund.SndukId, "1M", cancellationToken);
                            if (healPerf?.Data != null && healPerf.Data.Length > 0)
                            {
                                var existingRecent = await priceRepo.GetByFundIdAndDateRangeAsync(
                                    existingFund.Id,
                                    pointDate.AddDays(-14),
                                    pointDate,
                                    cancellationToken);
                                var existingDatesSet = existingRecent.Select(p => p.Date.Date).ToHashSet();
                                var healMissing = new List<FundPriceHistory>();

                                foreach (var pt in healPerf.Data)
                                {
                                    if (!DateTime.TryParse(pt.Date, out var ptDate)) continue;
                                    var d = ptDate.Date;
                                    if (d < pointDate.AddDays(-14) || d > pointDate) continue;
                                    if (d.DayOfWeek == DayOfWeek.Friday || d.DayOfWeek == DayOfWeek.Saturday) continue;
                                    if (existingDatesSet.Contains(d)) continue;
                                    if (!decimal.TryParse(pt.Price, out var ptPrice) || ptPrice <= 0) continue;

                                    healMissing.Add(new FundPriceHistory
                                    {
                                        FundId = existingFund.Id,
                                        Date = d,
                                        Price = ptPrice,
                                        Change = ParseDecimal(pt.Change),
                                        Performance = ParseDecimal(pt.Performance),
                                        CreatedAt = DateTime.UtcNow
                                    });
                                    existingDatesSet.Add(d);
                                }

                                if (healMissing.Count > 0)
                                {
                                    await priceRepo.AddRangeAsync(healMissing, cancellationToken);
                                }
                            }
                        }
                        catch (Exception healEx)
                        {
                            _logger.LogWarning(healEx, "Auto-heal recent prices failed for fund {Code}", existingFund.Code);
                        }
                    }

                    updatedFunds++;
                    detail.Status = FundSyncDetailStatus.Success;
                }
                catch (Exception ex)
                {
                    failedFunds++;
                    detail.Status = FundSyncDetailStatus.Failed;
                    detail.ErrorMessage = ex.Message;
                    _logger.LogError(ex, "Price sync: Failed to update price for fund {Code}", sndukFund.Code);
                }
                finally
                {
                    details.Add(detail);
                    _tracker.UpdateProgress(processedIndex, updatedFunds, failedFunds, sndukFund.Code, "Syncing prices");
                }
            }

            missingFundsReported = allDbFunds.Count(f => !matchedSndukIds.Contains(f.SndukId));

            if (details.Any())
            {
                await detailRepo.AddRangeAsync(details, cancellationToken);
            }

            stopwatch.Stop();
            var durationSeconds = Math.Round(stopwatch.Elapsed.TotalSeconds, 2);

            syncLog.UpdatedFunds = updatedFunds;
            syncLog.FailedFunds = failedFunds;
            syncLog.SkippedFunds = newFundsDetected;
            syncLog.Status = failedFunds > 0 ? FundSyncStatus.Partial : FundSyncStatus.Success;
            syncLog.FinishedAt = DateTime.UtcNow;
            syncLog.DurationSeconds = (int)stopwatch.Elapsed.TotalSeconds;

            var summaryParts = new List<string>();
            if (failedFunds > 0) summaryParts.Add($"{failedFunds} fund(s) failed");
            if (newFundsDetected > 0) summaryParts.Add($"{newFundsDetected} new funds detected, run a full sync");
            if (missingFundsReported > 0) summaryParts.Add($"{missingFundsReported} DB fund(s) missing from SNDUK list");
            syncLog.ErrorSummary = summaryParts.Count > 0 ? string.Join("; ", summaryParts) : null;

            logRepo.Update(syncLog);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);

            // Task 3 Hook: Invalidate Price Cache
            var priceCacheInvalidator = scope.ServiceProvider.GetService<IFundPriceCacheInvalidator>();
            if (priceCacheInvalidator != null)
            {
                await priceCacheInvalidator.InvalidatePriceCacheAsync(cancellationToken);
            }

            _logger.LogInformation("Fund price sync completed: {Updated} updated, {Failed} failed, {New} new, {Missing} missing, duration: {Duration}s",
                updatedFunds, failedFunds, newFundsDetected, missingFundsReported, durationSeconds);
            _tracker.SetCompleted($"اكتمل تحديث الأسعار: {updatedFunds} صندوق في {durationSeconds} ثانية");

            return new FundPriceSyncResultDto(
                TotalSndukFunds: sndukFunds.Length,
                UpdatedFunds: updatedFunds,
                MissingFromSndukCount: missingFundsReported,
                NewInSndukCount: newFundsDetected,
                DurationSeconds: durationSeconds,
                SyncedAtUtc: DateTime.UtcNow,
                Message: syncLog.ErrorSummary);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            syncLog.Status = FundSyncStatus.Failed;
            syncLog.FinishedAt = DateTime.UtcNow;
            syncLog.DurationSeconds = (int)stopwatch.Elapsed.TotalSeconds;
            syncLog.ErrorSummary = ex.Message;

            logRepo.Update(syncLog);
            try
            {
                await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);
            }
            catch { }

            _logger.LogError(ex, "Fund price sync job failed");
            _tracker.SetFailed(ex.Message);
            throw;
        }
    }

    public async Task<(List<FundSyncLog> Items, int TotalCount)> GetRunHistoryAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();
        return await logRepo.QueryPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<FetchFundMissingPricesResultDto> FetchMissingPricesForFundAsync(
        int fundId,
        string triggeredBy,
        bool bypassCooldown = false,
        CancellationToken cancellationToken = default)
    {
        var nowUtc = DateTime.UtcNow;
        var fundLock = SingleFundLocks.GetOrAdd(fundId, _ => new SemaphoreSlim(1, 1));
        if (!await fundLock.WaitAsync(0, cancellationToken))
        {
            _logger.LogWarning(
                "SingleFundMissingPrices rejected (already running): FundId={FundId}, User={User}, Time={Time:o}",
                fundId, triggeredBy, nowUtc);
            return new FetchFundMissingPricesResultDto
            {
                FundId = fundId,
                AlreadyRunning = true,
                RanAtUtc = nowUtc,
                TriggeredBy = triggeredBy,
                Message = "جاري سحب الأسعار لهذا الصندوق بالفعل، يرجى الانتظار"
            };
        }

        try
        {
            if (!bypassCooldown && SingleFundLastRunUtc.TryGetValue(fundId, out var lastRun))
            {
                var elapsed = (nowUtc - lastRun).TotalSeconds;
                if (elapsed < SingleFundCooldownSeconds)
                {
                    var remaining = (int)Math.Ceiling(SingleFundCooldownSeconds - elapsed);
                    _logger.LogInformation(
                        "SingleFundMissingPrices rejected (cooldown {Remaining}s): FundId={FundId}, User={User}, Time={Time:o}",
                        remaining, fundId, triggeredBy, nowUtc);
                    return new FetchFundMissingPricesResultDto
                    {
                        FundId = fundId,
                        OnCooldown = true,
                        CooldownRemainingSeconds = remaining,
                        RanAtUtc = nowUtc,
                        TriggeredBy = triggeredBy,
                        Message = $"يرجى الانتظار {remaining} ثانية قبل إعادة المحاولة لهذا الصندوق"
                    };
                }
            }

            using var scope = _services.CreateScope();
            var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
            var priceRepo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
            var sndukClient = scope.ServiceProvider.GetRequiredService<ISndukFundClient>();
            var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();
            var detailRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogDetailRepository>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var fund = await fundRepo.GetByIdAsync(fundId, cancellationToken);
            if (fund == null)
            {
                throw new KeyNotFoundException($"الصندوق رقم {fundId} غير موجود");
            }

            var result = new FetchFundMissingPricesResultDto
            {
                FundId = fund.Id,
                FundCode = fund.Code,
                FundNameAr = fund.NameAr,
                SndukId = fund.SndukId,
                RanAtUtc = nowUtc,
                TriggeredBy = triggeredBy
            };

            if (fund.SndukId <= 0)
            {
                result.NothingMissing = true;
                result.Message = "هذا الصندوق غير مرتبط بمعرف مصدر خارجي (SNDUK)";
                _logger.LogWarning(
                    "SingleFundMissingPrices skipped (no SndukId): Fund={Code} ({FundId}), User={User}, Time={Time:o}",
                    fund.Code, fund.Id, triggeredBy, nowUtc);
                return result;
            }

            // 1. Gap detection first: read stored dates and find missing weekday ranges
            var existingPoints = await priceRepo.GetByFundIdAsync(fund.Id, cancellationToken);
            var existingDates = existingPoints.Select(p => p.Date.Date).ToHashSet();

            var tz = Meezan.Infrastructure.Services.BackgroundServices.FundSyncBackgroundService.ResolveCairoTimeZone();
            var todayCairo = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, tz).Date;

            var missingWeekdays = new List<DateTime>();
            string timeframeToRequest;

            if (existingDates.Count == 0)
            {
                timeframeToRequest = "3Y";
            }
            else
            {
                var firstStoredDate = existingDates.Min();
                for (var d = firstStoredDate; d <= todayCairo; d = d.AddDays(1))
                {
                    if (d.DayOfWeek == DayOfWeek.Friday || d.DayOfWeek == DayOfWeek.Saturday)
                        continue;
                    if (!existingDates.Contains(d))
                        missingWeekdays.Add(d);
                }

                if (missingWeekdays.Count == 0)
                {
                    timeframeToRequest = "1M";
                }
                else
                {
                    var earliestMissing = missingWeekdays.Min();
                    var daysBack = (todayCairo - earliestMissing).TotalDays;
                    timeframeToRequest = daysBack switch
                    {
                        <= 28 => "1M",
                        <= 85 => "3M",
                        <= 175 => "6M",
                        <= 360 => "1Y",
                        _ => "3Y"
                    };
                }
            }

            result.TimeframeRequested = timeframeToRequest;
            result.MissingRangesFound = FormatDateRanges(missingWeekdays);

            // 2. Request from source only the smallest needed window (with fallback if empty)
            var perfResponse = await sndukClient.GetFundPerformanceAsync(fund.SndukId, timeframeToRequest, cancellationToken);
            if ((perfResponse?.Data == null || perfResponse.Data.Length == 0) && timeframeToRequest != "1Y")
            {
                perfResponse = await sndukClient.GetFundPerformanceAsync(fund.SndukId, "1Y", cancellationToken);
                if (perfResponse?.Data != null && perfResponse.Data.Length > 0)
                {
                    result.TimeframeRequested = "1Y";
                }
            }

            SingleFundLastRunUtc[fundId] = DateTime.UtcNow;

            if (perfResponse?.Data == null || perfResponse.Data.Length == 0)
            {
                result.NothingMissing = true;
                result.Message = "لا تتوفر بيانات تاريخية لهذا الصندوق في المصدر حالياً";
                await LogSingleFundRunAsync(logRepo, detailRepo, uow, fund, triggeredBy, nowUtc, result, null, cancellationToken);
                _logger.LogInformation(
                    "SingleFundMissingPrices no source data: Fund={Code} ({FundId}), User={User}, Time={Time:o}, Ranges={Ranges}, Added=0",
                    fund.Code, fund.Id, triggeredBy, nowUtc, string.Join(", ", result.MissingRangesFound));
                return result;
            }

            var sourceDates = new HashSet<DateTime>();
            var newPoints = new List<FundPriceHistory>();
            var addedDates = new List<DateTime>();

            foreach (var pt in perfResponse.Data)
            {
                if (!DateTime.TryParse(pt.Date, out var date)) continue;
                if (!decimal.TryParse(pt.Price, out var price) || price <= 0) continue;

                var d = date.Date;
                sourceDates.Add(d);

                // Insert ONLY dates that are missing in our data; never touch existing points
                if (!existingDates.Contains(d))
                {
                    newPoints.Add(new FundPriceHistory
                    {
                        FundId = fund.Id,
                        Date = d,
                        Price = price,
                        Change = ParseDecimal(pt.Change),
                        Performance = ParseDecimal(pt.Performance),
                        CreatedAt = DateTime.UtcNow
                    });
                    addedDates.Add(d);
                    existingDates.Add(d);
                }
            }

            addedDates.Sort();
            result.AddedCount = newPoints.Count;
            result.AddedDates = addedDates.Select(d => d.ToString("yyyy-MM-dd")).ToList();

            // Dates in the detected missing weekday window that the source itself lacks (holidays/no pricing)
            if (sourceDates.Count > 0 && missingWeekdays.Count > 0)
            {
                var minSourceDate = sourceDates.Min();
                var maxSourceDate = sourceDates.Max();
                var sourceLacking = missingWeekdays
                    .Where(d => d >= minSourceDate && d <= maxSourceDate && !sourceDates.Contains(d))
                    .OrderBy(d => d)
                    .ToList();
                result.SourceMissingDates = FormatDateRanges(sourceLacking);
            }

            if (result.MissingRangesFound.Count == 0 && addedDates.Count > 0)
            {
                result.MissingRangesFound = FormatDateRanges(addedDates);
            }

            if (newPoints.Count > 0)
            {
                await priceRepo.AddRangeAsync(newPoints, cancellationToken);
                await uow.SaveChangesAsync(cancellationToken);

                var priceCacheInvalidator = scope.ServiceProvider.GetService<IFundPriceCacheInvalidator>();
                if (priceCacheInvalidator != null)
                {
                    await priceCacheInvalidator.InvalidatePriceCacheAsync(cancellationToken);
                }

                var fundCache = scope.ServiceProvider.GetService<IFundCacheService>();
                if (fundCache != null)
                {
                    await fundCache.InvalidatePricesAsync(cancellationToken);
                }

                result.NothingMissing = false;
                var rangesText = string.Join("، ", FormatDateRanges(addedDates));
                var sourceLackText = result.SourceMissingDates.Count > 0
                    ? $" (أيام لا تتوفر لها أسعار في المصدر/عطلات: {string.Join("، ", result.SourceMissingDates)})"
                    : string.Empty;
                result.Message = $"تمت إضافة {newPoints.Count} سعر ناقص بنجاح للفترات: {rangesText}{sourceLackText}";
            }
            else
            {
                result.NothingMissing = true;
                result.Message = "لا توجد أسعار ناقصة";
            }

            await LogSingleFundRunAsync(logRepo, detailRepo, uow, fund, triggeredBy, nowUtc, result, null, cancellationToken);

            _logger.LogInformation(
                "SingleFundMissingPrices completed: Fund={Code} ({FundId}), User={User}, Time={Time:o}, Timeframe={Timeframe}, MissingRanges=[{Ranges}], AddedCount={Added}, SourceLacking=[{SourceLacking}]",
                fund.Code, fund.Id, triggeredBy, nowUtc, result.TimeframeRequested,
                string.Join(", ", result.MissingRangesFound), result.AddedCount, string.Join(", ", result.SourceMissingDates));

            return result;
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            _logger.LogError(
                ex,
                "SingleFundMissingPrices error: FundId={FundId}, User={User}, Time={Time:o}, Error={Error}",
                fundId, triggeredBy, nowUtc, ex.Message);
            throw;
        }
        finally
        {
            fundLock.Release();
        }
    }

    private static List<string> FormatDateRanges(IReadOnlyList<DateTime> sortedDates) => FundSyncParsers.FormatDateRanges(sortedDates);


    private static async Task LogSingleFundRunAsync(
        IFundSyncLogRepository logRepo,
        IFundSyncLogDetailRepository detailRepo,
        IUnitOfWork uow,
        Fund fund,
        string triggeredBy,
        DateTime startUtc,
        FetchFundMissingPricesResultDto result,
        string? error,
        CancellationToken ct)
    {
        var endUtc = DateTime.UtcNow;
        var log = new FundSyncLog
        {
            TriggeredBy = triggeredBy,
            Mode = "SingleFundMissingPrices",
            Status = error == null ? FundSyncStatus.Success : FundSyncStatus.Failed,
            TotalFunds = 1,
            UpdatedFunds = result.AddedCount > 0 ? 1 : 0,
            FailedFunds = error == null ? 0 : 1,
            SkippedFunds = result.AddedCount == 0 && error == null ? 1 : 0,
            RunAt = startUtc,
            FinishedAt = endUtc,
            DurationSeconds = (int)Math.Max(0, (endUtc - startUtc).TotalSeconds),
            ErrorSummary = error ?? $"[{fund.Code}] Added={result.AddedCount}, Timeframe={result.TimeframeRequested}"
        };

        await logRepo.AddAsync(log, ct);
        await uow.SaveChangesAsync(ct);

        var detail = new FundSyncLogDetail
        {
            FundSyncLogId = log.Id,
            FundId = fund.Id,
            FundCode = fund.Code,
            Status = error == null ? FundSyncDetailStatus.Success : FundSyncDetailStatus.Failed,
            ErrorMessage = error ?? result.Message,
            AttemptedAt = startUtc
        };
        await detailRepo.AddRangeAsync(new[] { detail }, ct);
        await uow.SaveChangesAsync(ct);
    }

    public Task<HistoricalDataPreviewResultDto> PreviewHistoricalDataAsync(int? fundId = null, CancellationToken cancellationToken = default)
        => new FundHistoricalImportService(_services, _logger).PreviewHistoricalDataAsync(fundId, cancellationToken);

    public Task<HistoricalDataCommitResultDto> CommitHistoricalDataAsync(int? fundId = null, bool overwriteDifferent = false, CancellationToken cancellationToken = default)
        => new FundHistoricalImportService(_services, _logger).CommitHistoricalDataAsync(fundId, overwriteDifferent, cancellationToken);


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
            await EnsureDefaultCategoriesAsync(categoryRepo, cancellationToken);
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
                    await AutoDeriveCategoriesAsync(fund, categoryRepo, overrideRepo, cancellationToken);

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

    public Task<FundCompareChartDto> GetFundCompareChartAsync(int fundId, string timeframe = "1Y", CancellationToken cancellationToken = default)
        => new FundCompareChartService(_services).GetFundCompareChartAsync(fundId, timeframe, cancellationToken);
}

