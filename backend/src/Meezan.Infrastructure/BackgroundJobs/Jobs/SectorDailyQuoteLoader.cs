using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.BackgroundJobs.Hosted;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.BackgroundJobs.Jobs;

/// <summary>
/// Loads and synchronizes stock market-value quotes and daily snapshots consumed by sector calculations.
/// </summary>
internal sealed class SectorDailyQuoteLoader
{
    private readonly ApplicationDbContext _db;

    public SectorDailyQuoteLoader(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<DateOnly> ResolveLatestTradingDateOrCairoTodayAsync(CancellationToken ct = default)
    {
        var latestSnapshotDate = await _db.StockDailySnapshots
            .OrderByDescending(s => s.TradingDate)
            .Select(s => (DateOnly?)s.TradingDate)
            .FirstOrDefaultAsync(ct);

        if (latestSnapshotDate.HasValue)
        {
            return latestSnapshotDate.Value;
        }

        return CairoTimeHelper.TodayCairoDate();
    }

    public async Task SyncMarketValuesAndSnapshotsAsync(
        DateOnly tradingDate,
        List<int>? affectedSectorIds,
        CancellationToken ct = default)
    {
        var activeStocksQuery = _db.Stocks
            .Include(s => s.MarketData)
            .Where(s => s.IsActive && s.DataStatus == StockDataStatus.Active);

        if (affectedSectorIds != null && affectedSectorIds.Count > 0)
        {
            activeStocksQuery = activeStocksQuery.Where(s => s.SectorId != null && affectedSectorIds.Contains(s.SectorId.Value));
        }

        var activeStocks = await activeStocksQuery.ToListAsync(ct);
        bool mdChanged = false;

        foreach (var st in activeStocks)
        {
            if (st.MarketData != null && st.MarketData.SharesOutstanding.HasValue && st.MarketData.SharesOutstanding.Value > 0)
            {
                var price = st.MarketData.ClosingPrice;
                if (!price.HasValue)
                {
                    price = _db.StockDailySnapshots
                        .Where(snap => snap.StockId == st.Id && snap.Price.HasValue && snap.Price.Value > 0)
                        .OrderByDescending(snap => snap.TradingDate)
                        .Select(snap => snap.Price)
                        .FirstOrDefault();

                    if (price.HasValue)
                    {
                        st.MarketData.ClosingPrice = price;
                        mdChanged = true;
                    }
                }

                if (price.HasValue && price.Value > 0)
                {
                    var expectedMv = price.Value * st.MarketData.SharesOutstanding.Value;
                    if (st.MarketData.MarketValue != expectedMv)
                    {
                        st.MarketData.MarketValue = expectedMv;
                        mdChanged = true;
                    }
                }
            }
        }

        if (mdChanged)
        {
            await _db.SaveChangesAsync(ct);
        }

        var allActiveStockInfo = await _db.Stocks
            .AsNoTracking()
            .Where(s => s.IsActive && s.DataStatus == StockDataStatus.Active)
            .Select(s => new
            {
                s.Id,
                s.SectorId,
                Shares = s.MarketData != null ? s.MarketData.SharesOutstanding : null,
                Price = s.MarketData != null ? s.MarketData.ClosingPrice : null,
                ChangePct = s.SupportResistance != null ? s.SupportResistance.ChangePct : null
            })
            .ToDictionaryAsync(s => s.Id, ct);

        var existingTodaySnaps = await _db.StockDailySnapshots
            .Where(s => s.TradingDate == tradingDate)
            .ToListAsync(ct);

        bool snapsChanged = false;
        foreach (var snap in existingTodaySnaps)
        {
            if (allActiveStockInfo.TryGetValue(snap.StockId, out var activeInfo))
            {
                if (activeInfo.Shares != null && snap.SharesUsed != activeInfo.Shares)
                {
                    snap.SharesUsed = activeInfo.Shares;
                    snapsChanged = true;
                }
                if (snap.SectorId != activeInfo.SectorId)
                {
                    snap.SectorId = activeInfo.SectorId;
                    snapsChanged = true;
                }
                if (activeInfo.Price != null && snap.Price != activeInfo.Price)
                {
                    snap.Price = activeInfo.Price;
                    snapsChanged = true;
                }
                if (activeInfo.ChangePct != null && snap.ChangePct != activeInfo.ChangePct)
                {
                    snap.ChangePct = activeInfo.ChangePct;
                    snapsChanged = true;
                }
            }
            else
            {
                _db.StockDailySnapshots.Remove(snap);
                snapsChanged = true;
            }
        }

        if (snapsChanged)
        {
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<List<StockDailySnapshot>> EnsureSnapshotsForDateAsync(
        DateOnly tradingDate,
        CancellationToken ct = default)
    {
        var snapshotsForDate = await _db.StockDailySnapshots
            .AsNoTracking()
            .Where(s => s.TradingDate == tradingDate)
            .ToListAsync(ct);

        if (snapshotsForDate.Count > 0)
        {
            return snapshotsForDate;
        }

        var liveStocks = await _db.Stocks
            .AsNoTracking()
            .Include(s => s.MarketData)
            .Include(s => s.SupportResistance)
            .Where(s => s.IsActive && s.DataStatus == StockDataStatus.Active)
            .ToListAsync(ct);

        var newSnapshots = new List<StockDailySnapshot>();
        foreach (var stock in liveStocks)
        {
            var md = stock.MarketData;
            var sr = stock.SupportResistance;
            var price = md?.ClosingPrice;
            var chgPct = sr?.ChangePct;
            decimal? prevClose = null;
            if (price.HasValue && chgPct.HasValue)
            {
                var denom = 1m + (chgPct.Value / 100m);
                if (denom != 0m)
                {
                    prevClose = Math.Round(price.Value / denom, 4);
                }
            }

            newSnapshots.Add(new StockDailySnapshot
            {
                StockId = stock.Id,
                Ticker = stock.Ticker,
                TradingDate = tradingDate,
                Price = price,
                PrevClose = prevClose,
                ChangePct = chgPct,
                SharesUsed = md?.SharesOutstanding,
                Currency = md?.Currency,
                SectorId = stock.SectorId,
                RecordedAt = DateTime.UtcNow
            });
        }

        if (newSnapshots.Count > 0)
        {
            _db.StockDailySnapshots.AddRange(newSnapshots);
            await _db.SaveChangesAsync(ct);
            return newSnapshots;
        }

        return snapshotsForDate;
    }

    public async Task<Dictionary<int, StockDailySnapshot>?> LoadPreviousTradingSnapshotsAsync(
        DateOnly tradingDate,
        CancellationToken ct = default)
    {
        var prevTradingDate = await _db.StockDailySnapshots
            .AsNoTracking()
            .Where(s => s.TradingDate < tradingDate)
            .OrderByDescending(s => s.TradingDate)
            .Select(s => (DateOnly?)s.TradingDate)
            .FirstOrDefaultAsync(ct);

        if (!prevTradingDate.HasValue)
        {
            return null;
        }

        var prevList = await _db.StockDailySnapshots
            .AsNoTracking()
            .Where(s => s.TradingDate == prevTradingDate.Value)
            .ToListAsync(ct);

        return prevList.ToDictionary(s => s.StockId);
    }
}
