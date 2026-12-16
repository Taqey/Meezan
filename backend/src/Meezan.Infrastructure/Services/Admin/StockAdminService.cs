using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Results;
using Meezan.Domain.Entities;
using Meezan.Domain.Services;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Services.Admin;

public sealed class StockAdminService : IStockAdminService
{
    private readonly ApplicationDbContext _db;
    private readonly ISimplyWallStClient _simplyWallSt;

    public StockAdminService(ApplicationDbContext db, ISimplyWallStClient simplyWallSt)
    {
        _db = db;
        _simplyWallSt = simplyWallSt;
    }

    public async Task<Result<UpdatedStockMetadataResult>> UpdateStockMetadataAsync(
        int stockId, UpdateStockMetadataDto req, CancellationToken ct = default)
    {
        var stock = await _db.Stocks.FirstOrDefaultAsync(s => s.Id == stockId, ct);
        if (stock is null)
            return Result.Failure<UpdatedStockMetadataResult>(Error.NotFound("Stock.NotFound", "Stock not found."));

        if (!string.IsNullOrWhiteSpace(req.Ticker))
            stock.Ticker = req.Ticker.Trim().ToUpperInvariant();
        if (req.NameAr is not null) stock.NameAr = req.NameAr.Trim();
        if (req.NameEn is not null) stock.NameEn = req.NameEn.Trim();
        if (req.IsActive.HasValue)
        {
            if (req.IsActive.Value)
                stock.Reactivate();
            else
                stock.Deactivate("Admin metadata update");
        }
        if (req.SectorId.HasValue)
        {
            stock.AssignSector(req.SectorId.Value > 0 ? req.SectorId.Value : null, isManual: true);
        }
        stock.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Result.Success(new UpdatedStockMetadataResult(
            stock.Id, stock.Ticker, stock.NameAr, stock.NameEn, stock.IsActive, stock.SectorId));
    }

    public async Task<Result<GrowthPegImportResultDto>> ImportGrowthAndPegAsync(
        IReadOnlyList<GrowthPegImportRowDto> rows, CancellationToken ct = default)
    {
        if (rows is null || rows.Count == 0)
            return Result.Failure<GrowthPegImportResultDto>(Error.Validation("GrowthPeg.Empty", "لا توجد صفوف للاستيراد."));

        var tickers = rows.Select(r => r.Ticker.Trim().ToUpperInvariant()).Distinct().ToList();
        var stocks = await _db.Stocks
            .Include(s => s.MarketData)
            .Where(s => tickers.Contains(s.Ticker))
            .ToListAsync(ct);

        var byTicker = stocks.ToDictionary(s => s.Ticker, StringComparer.OrdinalIgnoreCase);
        var updated = 0;

        foreach (var row in rows)
        {
            var key = row.Ticker.Trim().ToUpperInvariant();
            if (!byTicker.TryGetValue(key, out var stock)) continue;

            stock.MarketData ??= new StockMarketData { StockId = stock.Id };
            if (row.EarningsGrowthRate.HasValue) stock.MarketData.EarningsGrowthRate = row.EarningsGrowthRate;
            if (row.EpsGrowthRate.HasValue) stock.MarketData.EpsGrowthRate = row.EpsGrowthRate;

            var effectiveGrowth = row.EpsGrowthRate ?? row.EarningsGrowthRate ?? stock.MarketData.EpsGrowthRate ?? stock.MarketData.EarningsGrowthRate;
            stock.MarketData.PegRatio = row.PegRatio ?? PegCalculator.Compute(stock.MarketData.PeRatio, effectiveGrowth);
            updated++;
        }

        await _db.SaveChangesAsync(ct);
        return Result.Success(new GrowthPegImportResultDto(updated, rows.Count));
    }

    public async Task<GrowthPegSyncResultDto> SyncGrowthAndPegFromSimplyWallStAsync(CancellationToken ct = default)
    {
        var fetched = await _simplyWallSt.FetchEgxGrowthStocksAsync(ct);
        if (fetched.Count == 0)
            return new GrowthPegSyncResultDto(0, 0);

        var tickers = fetched.Select(x => x.Ticker).Distinct().ToList();
        var stocks = await _db.Stocks
            .Include(s => s.MarketData)
            .Where(s => tickers.Contains(s.Ticker))
            .ToListAsync(ct);

        var byTicker = stocks.ToDictionary(s => s.Ticker, StringComparer.OrdinalIgnoreCase);
        var updated = 0;

        foreach (var item in fetched)
        {
            if (!byTicker.TryGetValue(item.Ticker, out var stock)) continue;

            stock.MarketData ??= new StockMarketData { StockId = stock.Id };
            if (item.EarningsGrowthPct.HasValue)
                stock.MarketData.EarningsGrowthRate = item.EarningsGrowthPct;
            if (!stock.MarketData.PeRatio.HasValue && item.PeRatio.HasValue)
                stock.MarketData.PeRatio = item.PeRatio;

            var effectiveGrowth = stock.MarketData.EpsGrowthRate ?? stock.MarketData.EarningsGrowthRate;
            stock.MarketData.PegRatio = item.PegRatio ?? PegCalculator.Compute(stock.MarketData.PeRatio, effectiveGrowth);
            updated++;
        }

        await _db.SaveChangesAsync(ct);
        return new GrowthPegSyncResultDto(updated, fetched.Count);
    }
}
