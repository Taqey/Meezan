using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Domain.Services;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.BackgroundJobs.Jobs;

public class SectorDailyService : ISectorDailyService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<SectorDailyService> _logger;
    private readonly IIndexStaticCache? _indexStaticCache;
    private readonly SectorDailySettingsStore _settings;
    private readonly SectorDailyQueryStore _queries;
    private readonly SectorDailyQuoteLoader _quoteLoader;

    public const string UsdEgpRateKey = SectorDailySettingsStore.UsdEgpRateKey;
    public const string WeightingMethodKey = SectorDailySettingsStore.WeightingMethodKey;
    public const string ExternalSectorPullKey = SectorDailySettingsStore.ExternalSectorPullKey;
    public const decimal DefaultUsdEgpRate = SectorDailySettingsStore.DefaultUsdEgpRate;
    public const string DefaultWeightingMethod = SectorDailySettingsStore.DefaultWeightingMethod;

    public SectorDailyService(ApplicationDbContext db, ILogger<SectorDailyService> logger, IIndexStaticCache? indexStaticCache = null)
    {
        _db = db;
        _logger = logger;
        _indexStaticCache = indexStaticCache;
        _settings = new SectorDailySettingsStore(db);
        _queries = new SectorDailyQueryStore(db);
        _quoteLoader = new SectorDailyQuoteLoader(db);
    }

    public Task<decimal> GetUsdEgpRateAsync(CancellationToken ct = default) => _settings.GetUsdEgpRateAsync(ct);
    public Task SetUsdEgpRateAsync(decimal rate, CancellationToken ct = default) => _settings.SetUsdEgpRateAsync(rate, ct);
    public Task<string> GetWeightingMethodAsync(CancellationToken ct = default) => _settings.GetWeightingMethodAsync(ct);
    public Task SetWeightingMethodAsync(string method, CancellationToken ct = default) => _settings.SetWeightingMethodAsync(method, ct);
    public Task<bool> IsExternalSectorPullEnabledAsync(CancellationToken ct = default) => _settings.IsExternalSectorPullEnabledAsync(ct);
    public Task SetExternalSectorPullEnabledAsync(bool enabled, CancellationToken ct = default) => _settings.SetExternalSectorPullEnabledAsync(enabled, ct);

    public async Task<List<SectorDaily>> RecalculateSectorsAsync(List<int>? affectedSectorIds, string reason, CancellationToken ct = default)
    {
        _logger.LogInformation("RecalculateSectorsAsync invoked. Reason: {Reason}, AffectedSectors: {Sectors}",
            reason, affectedSectorIds != null ? string.Join(",", affectedSectorIds) : "ALL");

        var tradingDate = await _quoteLoader.ResolveLatestTradingDateOrCairoTodayAsync(ct);
        await _quoteLoader.SyncMarketValuesAndSnapshotsAsync(tradingDate, affectedSectorIds, ct);

        var results = await CalculateAsync(
            targetTradingDate: tradingDate,
            specificSectorIds: affectedSectorIds,
            triggeredBy: reason,
            ct: ct);

        if (_indexStaticCache != null)
        {
            try
            {
                await _indexStaticCache.InvalidateAsync("SECTORAL-INDICES", ct);
                await _indexStaticCache.InvalidateAsync(null, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error invalidating index cache during RecalculateSectorsAsync");
            }
        }

        return results;
    }

    public async Task<List<SectorDaily>> CalculateAsync(
        DateOnly? targetTradingDate = null,
        List<int>? specificSectorIds = null,
        string triggeredBy = "Job",
        CancellationToken ct = default)
    {
        _logger.LogInformation("SectorDailyService.CalculateAsync triggered by '{TriggeredBy}' for date: {Date}",
            triggeredBy, targetTradingDate?.ToString("yyyy-MM-dd") ?? "latest");

        var tradingDate = targetTradingDate ?? await _quoteLoader.ResolveLatestTradingDateOrCairoTodayAsync(ct);
        var usdEgpRate = await GetUsdEgpRateAsync(ct);
        var weightingMethod = await GetWeightingMethodAsync(ct);

        var snapshotsForDate = await _quoteLoader.EnsureSnapshotsForDateAsync(tradingDate, ct);

        var sectorsQuery = _db.Sectors.AsNoTracking();
        if (specificSectorIds != null && specificSectorIds.Count > 0)
        {
            sectorsQuery = sectorsQuery.Where(s => specificSectorIds.Contains(s.Id));
        }
        var sectors = await sectorsQuery.ToListAsync(ct);

        var currentStocks = await _db.Stocks
            .AsNoTracking()
            .Include(s => s.MarketData)
            .Include(s => s.SupportResistance)
            .Include(s => s.IndexConstituents)
                .ThenInclude(c => c.Index)
            .Where(s => s.IsActive && s.DataStatus == StockDataStatus.Active)
            .ToListAsync(ct);

        var snapshotMap = snapshotsForDate.ToDictionary(s => s.StockId);
        var prevSnapshotsMap = await _quoteLoader.LoadPreviousTradingSnapshotsAsync(tradingDate, ct);

        var results = SectorDailyRowBuilder.BuildRows(
            sectors,
            currentStocks,
            snapshotMap,
            prevSnapshotsMap,
            tradingDate,
            usdEgpRate,
            weightingMethod,
            _logger);

        await SectorDailyPersistenceHelper.UpsertAsync(_db, results, ct);
        _logger.LogInformation("Successfully saved {Count} SectorDaily rows for {Date}", results.Count, tradingDate);

        return results;
    }

    public async Task<int> RecomputeDateRangeAsync(DateOnly fromDate, DateOnly toDate, CancellationToken ct = default)
    {
        _logger.LogInformation("Recomputing SectorDaily date range from {From} to {To}", fromDate, toDate);

        var distinctDates = await _db.StockDailySnapshots
            .AsNoTracking()
            .Where(s => s.TradingDate >= fromDate && s.TradingDate <= toDate)
            .Select(s => s.TradingDate)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync(ct);

        if (distinctDates.Count == 0)
        {
            distinctDates = [toDate];
        }

        int count = 0;
        foreach (var date in distinctDates)
        {
            var rows = await CalculateAsync(date, specificSectorIds: null, triggeredBy: "DateRangeRecompute", ct: ct);
            count += rows.Count;
        }

        return count;
    }

    public Task<List<SectorDaily>> GetLatestPerSectorAsync(CancellationToken ct = default) => _queries.GetLatestPerSectorAsync(ct);
    public Task<SectorDaily?> GetLatestForSectorAsync(int sectorId, CancellationToken ct = default) => _queries.GetLatestForSectorAsync(sectorId, ct);
    public Task<List<SectorDaily>> GetHistoryForSectorAsync(int sectorId, int maxDays = 30, CancellationToken ct = default) => _queries.GetHistoryForSectorAsync(sectorId, maxDays, ct);
}
