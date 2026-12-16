using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Features.Sectors.DTOs;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Repositories.Stocks;

public class StockRepository : IStockRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ISectorStaticCache _sectorStaticCache;

    public StockRepository(ApplicationDbContext context, ISectorStaticCache sectorStaticCache)
    {
        _context = context;
        _sectorStaticCache = sectorStaticCache;
    }

    public async Task<Stock?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Stocks.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Stock?> GetByIdWithSectorAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .Include(s => s.Sector)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Stock?> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .Include(s => s.Sector)
            .Where(s => s.IsActive)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), cancellationToken);
    }

    /// <summary>
    /// Like <see cref="GetByTickerAsync"/> but also returns deactivated stocks.
    /// Used by the Excel upload flow so that a previously-deactivated stock with the
    /// same ticker is found and updated (or reactivated) rather than causing a
    /// unique-constraint violation on the Stocks.Ticker column.
    /// </summary>
    public async Task<Stock?> GetByTickerIncludingInactiveAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .Include(s => s.Sector)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), cancellationToken);
    }

    public async Task<Stock?> GetBySymbolCodeAsync(string symbolCode, CancellationToken cancellationToken = default)
    {
        return await GetByTickerIncludingInactiveAsync(symbolCode, cancellationToken);
    }

    public async Task<List<Stock>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .Include(s => s.Sector)
            .Where(s => s.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Stock>> GetAllWithMarketDataAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .AsNoTracking()
            .Where(s => s.IsActive)
            .Include(s => s.Sector)
            .Include(s => s.MarketData)
            .Include(s => s.FairValue)
                .ThenInclude(fv => fv!.Methods)
            .Include(s => s.SupportResistance)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Stock>> GetStocksBySectorIdAsync(int sectorId, CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .AsNoTracking()
            .Where(s => s.IsActive && s.SectorId == sectorId)
            .Include(s => s.MarketData)
            .ToListAsync(cancellationToken);
    }

    public async Task<Stock?> GetByTickerWithMarketDataAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .Include(s => s.MarketData)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), cancellationToken);
    }

    public async Task<List<Meezan.Application.Features.Scraping.Services.FairValueCalculator.SectorPeerData>> GetSectorPeerDataAsync(
        int sectorId, int excludeStockId, CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .Where(s => s.SectorId == sectorId && s.Id != excludeStockId && s.MarketData != null)
            .Select(s => new Meezan.Application.Features.Scraping.Services.FairValueCalculator.SectorPeerData(
                s.Id,
                s.SectorId,
                s.MarketData!.PeRatio,
                s.MarketData!.PbRatio
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<Stock?> GetByTickerWithFullDetailsAsync(
        string ticker, CancellationToken cancellationToken = default)
    {
        var upper = ticker.Trim().ToUpper();
        return await _context.Stocks
            .Where(s => s.IsActive)
            .Include(s => s.Sector)
            .Include(s => s.IndexConstituents)
                .ThenInclude(ic => ic.Index)
            .Include(s => s.ShariahCompliance)
            // Activity hard gate: when نشاط الشركة is itself prohibited the stock is out
            // at the first screening gate, so its source opinions are not read at all.
            // (Predicate goes through the child's own navigation — EF cannot translate the
            // parent lambda parameter inside a filtered Include.)
            // ShariahMetrics MUST be included BEFORE the filtered include on ShariahSourceOpinions,
            // because the filter predicate references o.Stock.ShariahMetrics.
            .Include(s => s.ShariahMetrics)
            .Include(s => s.ShariahSourceOpinions.Where(o =>
                o.Stock.ShariahMetrics == null
                || o.Stock.ShariahMetrics.CoreActivityCompliant == null
                || o.Stock.ShariahMetrics.CoreActivityCompliant == true))
            .Include(s => s.MarketData)
            .Include(s => s.FairValue)
                .ThenInclude(fv => fv!.Methods)
            .Include(s => s.SupportResistance)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == upper, cancellationToken);
    }

    public Task<(List<StockListProjection> Items, int TotalCount)> QueryPagedAsync(
        StockListFilter f, CancellationToken cancellationToken = default)
        => new StockPagedReadQuery(_context).QueryPagedAsync(f, cancellationToken);

    public async Task<List<Stock>> GetByTickersIncludingInactiveAsync(
        IEnumerable<string> tickers, CancellationToken cancellationToken = default)
    {
        var upper = tickers
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToUpper())
            .Distinct()
            .ToList();

        if (upper.Count == 0) return new List<Stock>();

        // NOTE: deliberately NO IsActive filter — the operator refresh must be able
        // to target deactivated/flagged stocks. Tracking query (no AsNoTracking) so
        // the caller can persist DataStatus restorations on success.
        return await _context.Stocks
            .Include(s => s.Sector)
            .Include(s => s.MarketData)
            .Where(s => upper.Contains(s.Ticker.ToUpper()))
            .ToListAsync(cancellationToken);
    }

    public async Task<Sector?> GetOrCreateSectorAsync(string? nameAr, string? nameEn, CancellationToken cancellationToken = default)
    {
        var cleanAr = nameAr?.Trim();
        var cleanEn = nameEn?.Trim();

        if (string.IsNullOrWhiteSpace(cleanAr) && string.IsNullOrWhiteSpace(cleanEn))
        {
            return null;
        }

        var sector = await _context.Sectors
            .FirstOrDefaultAsync(s =>
                (!string.IsNullOrEmpty(cleanEn) && s.NameEn.ToUpper() == cleanEn.ToUpper()) ||
                (!string.IsNullOrEmpty(cleanAr) && s.NameAr == cleanAr),
                cancellationToken);

        if (sector == null)
        {
            sector = new Sector
            {
                NameAr = cleanAr ?? cleanEn ?? string.Empty,
                NameEn = cleanEn ?? cleanAr ?? string.Empty
            };
            await _context.Sectors.AddAsync(sector, cancellationToken);
            // NOTE: Do NOT call SaveChangesAsync here — this method is called
            // from within the upload handler's ambient transaction.  The sector
            // row will be flushed by the handler's own SaveChangesAsync call.
            // Previously calling SaveChanges here could cause a duplicate-key
            // error when two rows race to create the same sector, or promote the
            // local transaction to a distributed transaction on SQL Server.
        }

        return sector;
    }

    public async Task<(Sector? Sector, bool IsNew)> GetOrCreateSectorWithFlagAsync(
        string? nameAr, string? nameEn, CancellationToken cancellationToken = default)
    {
        var cleanAr = nameAr?.Trim();
        var cleanEn = nameEn?.Trim();

        if (string.IsNullOrWhiteSpace(cleanAr) && string.IsNullOrWhiteSpace(cleanEn))
            return (null, false);

        var sector = await _context.Sectors
            .FirstOrDefaultAsync(s =>
                (!string.IsNullOrEmpty(cleanEn) && s.NameEn.ToUpper() == cleanEn.ToUpper()) ||
                (!string.IsNullOrEmpty(cleanAr) && s.NameAr == cleanAr),
                cancellationToken);

        if (sector != null)
            return (sector, false);

        sector = new Sector
        {
            NameAr = cleanAr ?? cleanEn ?? string.Empty,
            NameEn = cleanEn ?? cleanAr ?? string.Empty
        };
        await _context.Sectors.AddAsync(sector, cancellationToken);
        return (sector, true);
    }

    /// <summary>
    /// Returns ALL stocks (active + inactive) with only essential columns loaded.
    /// Used by the Excel-upload flow to build an in-memory Arabic-name lookup table
    /// without issuing one query per file row.
    /// </summary>
    public async Task<List<Stock>> GetAllIncludingInactiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .AsNoTracking()
            .Select(s => new Stock
            {
                Id = s.Id,
                Ticker = s.Ticker,
                NameAr = s.NameAr,
                NameEn = s.NameEn,
                SectorId = s.SectorId,
                IsActive = s.IsActive,
                DeactivatedAt = s.DeactivatedAt,
                DeactivationReason = s.DeactivationReason
            })
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Stock stock, CancellationToken cancellationToken = default)
    {
        await _context.Stocks.AddAsync(stock, cancellationToken);
    }

    public Task UpdateAsync(Stock stock, CancellationToken cancellationToken = default)
    {
        _context.Stocks.Update(stock);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// EGX33 membership input for overall-verdict recomputes (same weight as a
    /// board opinion). Compares upper-cased codes in SQL: expression trees cannot
    /// call ShariahStatusResolver.IsShariahIndexCode, so the spellings are inlined.
    /// </summary>
    public async Task<bool> IsShariahIndexMemberAsync(int stockId, CancellationToken cancellationToken = default)
    {
        return await _context.IndexConstituents.AsNoTracking().AnyAsync(
            ic => ic.StockId == stockId && ic.Index != null
                && (ic.Index.Code.ToUpper() == "EGX 33" || ic.Index.Code.ToUpper() == "EGX33" || ic.Index.Code.ToUpper() == "SHARIAH"),
            cancellationToken);
    }

    /// <summary>
    /// Marks the given stocks Active again after a successful operator-driven
    /// re-scrape. Uses ExecuteUpdate (single SQL, no change tracking) so the
    /// entity graph held by the caller is never marked Modified.
    /// </summary>
    public async Task SetActiveDataStatusAsync(
        IEnumerable<int> stockIds, CancellationToken cancellationToken = default)
    {
        var ids = stockIds.Distinct().ToList();
        if (ids.Count == 0) return;

        await _context.Stocks
            .Where(s => ids.Contains(s.Id))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.DataStatus, StockDataStatus.Active)
                .SetProperty(s => s.UpdatedAt, DateTime.UtcNow),
            cancellationToken);
    }

    public async Task DeactivateAsync(int stockId, string reason, CancellationToken cancellationToken = default)
    {
        // Soft-deactivation — the row and all child data stay in the DB.
        // IsActive = false hides the stock from all normal read queries.
        await _context.Stocks
            .Where(s => s.Id == stockId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.IsActive, false)
                .SetProperty(s => s.DeactivatedAt, DateTime.UtcNow)
                .SetProperty(s => s.DeactivationReason, reason)
                .SetProperty(s => s.UpdatedAt, DateTime.UtcNow),
            cancellationToken);
    }

    public async Task ReactivateAsync(int stockId, CancellationToken cancellationToken = default)
    {
        await _context.Stocks
            .Where(s => s.Id == stockId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.IsActive, true)
                .SetProperty(s => s.DataStatus, StockDataStatus.Active)
                .SetProperty(s => s.DeactivatedAt, (DateTime?)null)
                .SetProperty(s => s.DeactivationReason, (string?)null)
                .SetProperty(s => s.UpdatedAt, DateTime.UtcNow),
            cancellationToken);
    }

    public async Task<List<Stock>> GetDeactivatedStocksAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .AsNoTracking()
            .Where(s => !s.IsActive)
            .Include(s => s.MarketData)
            .Include(s => s.Sector)
            .OrderByDescending(s => s.DeactivatedAt)
            .ToListAsync(cancellationToken);
    }


    public async Task<List<SectorSummaryDto>> GetSectorsWithCountAsync(
        CancellationToken cancellationToken = default)
    {
        // 1. Static sector definitions from cache (L1/L2)
        var staticSectors = await _sectorStaticCache.GetAsync(cancellationToken);

        // 2. Set-based aggregate query grouped by SectorId in SQL:
        // Visible population only: active stocks with market data and a sector.
        // Compliance: reads stored ShariahCompliance.Status directly with activity gate.
        var aggregates = await _context.Stocks
            .AsNoTracking()
            .Where(s => s.IsActive
                && s.DataStatus == Meezan.Domain.Enums.StockDataStatus.Active
                && s.MarketData != null
                && s.SectorId != null)
            .GroupBy(s => s.SectorId!.Value)
            .Select(g => new
            {
                SectorId = g.Key,
                TotalCount = g.Count(),
                CompliantCount = g.Count(s =>
                    (s.ShariahMetrics != null && s.ShariahMetrics.CoreActivityCompliantOverride != null
                        ? (s.ShariahMetrics.CoreActivityCompliantOverride == false ? ShariahStatus.NonCompliant
                            : (s.ShariahCompliance != null ? s.ShariahCompliance.Status : ShariahStatus.Pending))
                        : (s.ShariahMetrics != null && s.ShariahMetrics.CoreActivityCompliant == false
                            ? ShariahStatus.NonCompliant
                            : (s.ShariahCompliance != null ? s.ShariahCompliance.Status : ShariahStatus.Pending)))
                    == ShariahStatus.Compliant),
                ChangeSum = g.Sum(s => s.SupportResistance != null ? (s.SupportResistance.ChangePct ?? 0m) : 0m),
                ChangeN = g.Count(s => s.SupportResistance != null && s.SupportResistance.ChangePct != null),
                MarketCapSum = g.Sum(s => s.MarketData != null ? (s.MarketData.MarketValue ?? 0m) : 0m),
                HasCap = g.Any(s => s.MarketData != null && s.MarketData.MarketValue != null),
                CompliantMarketCapSum = g.Sum(s =>
                    ((s.ShariahMetrics != null && s.ShariahMetrics.CoreActivityCompliantOverride != null
                        ? (s.ShariahMetrics.CoreActivityCompliantOverride == false ? ShariahStatus.NonCompliant
                            : (s.ShariahCompliance != null ? s.ShariahCompliance.Status : ShariahStatus.Pending))
                        : (s.ShariahMetrics != null && s.ShariahMetrics.CoreActivityCompliant == false
                            ? ShariahStatus.NonCompliant
                            : (s.ShariahCompliance != null ? s.ShariahCompliance.Status : ShariahStatus.Pending)))
                    == ShariahStatus.Compliant) && s.MarketData != null ? (s.MarketData.MarketValue ?? 0m) : 0m),
                HasCompliantCap = g.Any(s =>
                    ((s.ShariahMetrics != null && s.ShariahMetrics.CoreActivityCompliantOverride != null
                        ? (s.ShariahMetrics.CoreActivityCompliantOverride == false ? ShariahStatus.NonCompliant
                            : (s.ShariahCompliance != null ? s.ShariahCompliance.Status : ShariahStatus.Pending))
                        : (s.ShariahMetrics != null && s.ShariahMetrics.CoreActivityCompliant == false
                            ? ShariahStatus.NonCompliant
                            : (s.ShariahCompliance != null ? s.ShariahCompliance.Status : ShariahStatus.Pending)))
                    == ShariahStatus.Compliant) && s.MarketData != null && s.MarketData.MarketValue != null),
                PeSum = g.Sum(s => (s.MarketData != null && s.MarketData.PeRatio != null && s.MarketData.PeRatio > 0) ? s.MarketData.PeRatio.Value : 0m),
                PeN = g.Count(s => s.MarketData != null && s.MarketData.PeRatio != null && s.MarketData.PeRatio > 0)
            })
            .ToListAsync(cancellationToken);

        var aggBySectorId = aggregates.ToDictionary(a => a.SectorId);
        var sectorDict = staticSectors.ToDictionary(s => s.Id);

        // Load latest SectorDaily rows as the SINGLE SOURCE OF TRUTH
        var latestDate = await _context.SectorDailies
            .MaxAsync(sd => (DateOnly?)sd.TradingDate, cancellationToken);

        Dictionary<int, SectorDaily> sectorDailyMap = new();
        if (latestDate.HasValue)
        {
            var dailies = await _context.SectorDailies
                .AsNoTracking()
                .Where(sd => sd.TradingDate == latestDate.Value)
                .ToListAsync(cancellationToken);
            sectorDailyMap = dailies.ToDictionary(d => d.SectorId);
        }

        var result = new List<SectorSummaryDto>(aggregates.Count);
        foreach (var agg in aggregates)
        {
            if (!sectorDict.TryGetValue(agg.SectorId, out var sec)) continue;

            sectorDailyMap.TryGetValue(agg.SectorId, out var daily);

            // Single source of truth: changePct and marketCap from sector_daily when present!
            decimal? changePct = daily?.ChangePct;
            decimal? changePctUncapped = daily?.ChangePctUncapped;
            decimal? marketCap = daily != null && daily.TotalMarketCap > 0 ? daily.TotalMarketCap : (agg.HasCap ? agg.MarketCapSum : null);

            result.Add(new SectorSummaryDto(
                sec.Id,
                sec.NameAr,
                sec.NameEn,
                agg.TotalCount,
                agg.CompliantCount,
                agg.TotalCount > 0 ? Math.Round(100m * agg.CompliantCount / agg.TotalCount, 1) : null,
                changePct,
                changePctUncapped,
                marketCap,
                agg.HasCompliantCap ? agg.CompliantMarketCapSum : null,
                agg.PeN > 0 ? Math.Round(agg.PeSum / agg.PeN, 2) : null,
                daily?.TradingDate.ToString("yyyy-MM-dd"),
                daily?.ComputedAt,
                daily?.Approximate ?? false,
                daily?.StocksUsed ?? 0,
                daily?.Advancers ?? 0,
                daily?.Decliners ?? 0,
                daily?.Unchanged ?? 0,
                daily?.TopContributorsJson));
        }

        return result
            .OrderByDescending(s => s.StocksCount)
            .ToList();
    }
}
