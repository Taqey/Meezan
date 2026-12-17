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

        var results = new List<SectorDaily>();

        foreach (var sector in sectors)
        {
            var sectorStocks = currentStocks.Where(s => s.SectorId == sector.Id).ToList();
            int stocksTotal = sectorStocks.Count;

            var validItems = new List<SectorStockCalcItem>();
            decimal totalSectorMarketCap = 0m;
            decimal potentialWeightSum = 0m;

            foreach (var stock in sectorStocks)
            {
                snapshotMap.TryGetValue(stock.Id, out var snap);

                var price = stock.MarketData?.ClosingPrice ?? snap?.Price;
                var chgPct = stock.SupportResistance?.ChangePct ?? snap?.ChangePct;
                var shares = stock.MarketData?.SharesOutstanding ?? snap?.SharesUsed;
                var curr = stock.MarketData?.Currency ?? snap?.Currency;

                var isUsd = (curr != null && curr.Contains("دولار", StringComparison.OrdinalIgnoreCase)) ||
                            (stock.MarketData?.Currency != null && stock.MarketData.Currency.Contains("دولار", StringComparison.OrdinalIgnoreCase));
                var currencyFactor = isUsd ? usdEgpRate : 1.0m;

                if (price.HasValue && price.Value > 0 && shares.HasValue && shares.Value > 0)
                {
                    totalSectorMarketCap += price.Value * shares.Value * currencyFactor;
                }

                if (prevSnapshotsMap != null && prevSnapshotsMap.TryGetValue(stock.Id, out var prevSnap))
                {
                    if (shares.HasValue && prevSnap.SharesUsed.HasValue &&
                        shares.Value != prevSnap.SharesUsed.Value &&
                        price.HasValue && prevSnap.Price.HasValue &&
                        price.Value == prevSnap.Price.Value && (chgPct ?? 0m) == 0m)
                    {
                        _logger.LogWarning("Corporate action detected for {Ticker}: shares changed from {Old} to {New} with unadjusted price. Excluded for {Date}.",
                            stock.Ticker, prevSnap.SharesUsed, shares, tradingDate);
                        continue;
                    }
                }

                if (!price.HasValue || price.Value <= 0 || !shares.HasValue || shares.Value <= 0)
                {
                    continue;
                }

                decimal r_i;
                if (chgPct.HasValue)
                {
                    r_i = chgPct.Value / 100m;
                }
                else if (snap?.PrevClose.HasValue == true && snap.PrevClose.Value > 0)
                {
                    r_i = (price.Value / snap.PrevClose.Value) - 1.0m;
                }
                else
                {
                    r_i = 0m;
                }

                decimal rawWeight;
                if (weightingMethod.Equals("displayedWeight", StringComparison.OrdinalIgnoreCase))
                {
                    var constituent = stock.IndexConstituents.FirstOrDefault(c =>
                        c.Index != null && (c.Index.Code == "Sectoral-Indices" || c.Index.Code == "SECTORAL-INDICES"));
                    rawWeight = constituent?.Weight ?? 0m;
                    if (rawWeight <= 0) rawWeight = 1m;
                }
                else
                {
                    rawWeight = price.Value * shares.Value * currencyFactor;
                }

                potentialWeightSum += rawWeight;

                validItems.Add(new SectorStockCalcItem(
                    stock.Ticker,
                    rawWeight,
                    r_i,
                    chgPct ?? (r_i * 100m),
                    price.Value
                ));
            }

            results.Add(SectorDailyCalculator.ComputeSectorDaily(
                sector.Id,
                tradingDate,
                stocksTotal,
                totalSectorMarketCap,
                potentialWeightSum,
                validItems,
                weightingMethod));
        }

        foreach (var row in results)
        {
            var existing = await _db.SectorDailies
                .FirstOrDefaultAsync(s => s.SectorId == row.SectorId && s.TradingDate == row.TradingDate, ct);

            if (existing != null)
            {
                existing.ChangePct = row.ChangePct;
                existing.ChangePctUncapped = row.ChangePctUncapped;
                existing.TotalMarketCap = row.TotalMarketCap;
                existing.Advancers = row.Advancers;
                existing.Decliners = row.Decliners;
                existing.Unchanged = row.Unchanged;
                existing.StocksUsed = row.StocksUsed;
                existing.StocksTotal = row.StocksTotal;
                existing.CoveragePct = row.CoveragePct;
                existing.Approximate = row.Approximate;
                existing.ShareOfWeightRose = row.ShareOfWeightRose;
                existing.TopContributorsJson = row.TopContributorsJson;
                existing.MethodUsed = row.MethodUsed;
                existing.ComputedAt = DateTime.UtcNow;
            }
            else
            {
                _db.SectorDailies.Add(row);
            }
        }

        await _db.SaveChangesAsync(ct);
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
