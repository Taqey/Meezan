using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.BackgroundJobs.Hosted;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Detects weekday gaps in a single fund's stored price history and fetches only the minimal missing window from SNDUK.
/// </summary>
public sealed class FundMissingPriceFetcher
{
    private readonly IServiceProvider _services;
    private readonly ILogger<FundMissingPriceFetcher> _logger;
    private readonly ISingleFundRunGuard _singleFundGuard;

    public FundMissingPriceFetcher(
        IServiceProvider services,
        ILogger<FundMissingPriceFetcher> logger,
        ISingleFundRunGuard singleFundGuard)
    {
        _services = services;
        _logger = logger;
        _singleFundGuard = singleFundGuard;
    }

    public async Task<FetchFundMissingPricesResultDto> FetchAsync(
        int fundId,
        string triggeredBy,
        bool bypassCooldown = false,
        CancellationToken cancellationToken = default)
    {
        var nowUtc = DateTime.UtcNow;
        if (!await _singleFundGuard.TryEnterAsync(fundId, cancellationToken))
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
            if (!bypassCooldown && _singleFundGuard.GetCooldownRemainingSeconds(fundId, nowUtc) is int remaining)
            {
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

            var existingPoints = await priceRepo.GetByFundIdAsync(fund.Id, cancellationToken);
            var existingDates = existingPoints.Select(p => p.Date.Date).ToHashSet();

            var tz = FundSyncBackgroundService.ResolveCairoTimeZone();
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
            result.MissingRangesFound = FundSyncParsers.FormatDateRanges(missingWeekdays);

            var perfResponse = await sndukClient.GetFundPerformanceAsync(fund.SndukId, timeframeToRequest, cancellationToken);
            if ((perfResponse?.Data == null || perfResponse.Data.Length == 0) && timeframeToRequest != "1Y")
            {
                perfResponse = await sndukClient.GetFundPerformanceAsync(fund.SndukId, "1Y", cancellationToken);
                if (perfResponse?.Data != null && perfResponse.Data.Length > 0)
                {
                    result.TimeframeRequested = "1Y";
                }
            }

            _singleFundGuard.MarkCompleted(fundId, DateTime.UtcNow);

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

                if (!existingDates.Contains(d))
                {
                    newPoints.Add(new FundPriceHistory
                    {
                        FundId = fund.Id,
                        Date = d,
                        Price = price,
                        Change = FundSyncParsers.ParseDecimal(pt.Change),
                        Performance = FundSyncParsers.ParseDecimal(pt.Performance),
                        CreatedAt = DateTime.UtcNow
                    });
                    addedDates.Add(d);
                    existingDates.Add(d);
                }
            }

            addedDates.Sort();
            result.AddedCount = newPoints.Count;
            result.AddedDates = addedDates.Select(d => d.ToString("yyyy-MM-dd")).ToList();

            if (sourceDates.Count > 0 && missingWeekdays.Count > 0)
            {
                var minSourceDate = sourceDates.Min();
                var maxSourceDate = sourceDates.Max();
                var sourceLacking = missingWeekdays
                    .Where(d => d >= minSourceDate && d <= maxSourceDate && !sourceDates.Contains(d))
                    .OrderBy(d => d)
                    .ToList();
                result.SourceMissingDates = FundSyncParsers.FormatDateRanges(sourceLacking);
            }

            if (result.MissingRangesFound.Count == 0 && addedDates.Count > 0)
            {
                result.MissingRangesFound = FundSyncParsers.FormatDateRanges(addedDates);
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
                var rangesText = string.Join("، ", FundSyncParsers.FormatDateRanges(addedDates));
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
            _singleFundGuard.Exit(fundId);
        }
    }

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
        await detailRepo.AddRangeAsync([detail], ct);
        await uow.SaveChangesAsync(ct);
    }
}
