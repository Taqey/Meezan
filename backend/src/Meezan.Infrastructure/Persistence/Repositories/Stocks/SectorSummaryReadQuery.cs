using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Features.Sectors.DTOs;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Repositories.Stocks;

internal sealed class SectorSummaryReadQuery
{
    private readonly ApplicationDbContext _context;
    private readonly ISectorStaticCache _sectorStaticCache;

    public SectorSummaryReadQuery(ApplicationDbContext context, ISectorStaticCache sectorStaticCache)
    {
        _context = context;
        _sectorStaticCache = sectorStaticCache;
    }

    public async Task<List<SectorSummaryDto>> GetAsync(CancellationToken cancellationToken = default)
    {
        var staticSectors = await _sectorStaticCache.GetAsync(cancellationToken);

        var aggregates = await _context.Stocks
            .AsNoTracking()
            .Where(s => s.IsActive
                && s.DataStatus == StockDataStatus.Active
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

        var sectorDict = staticSectors.ToDictionary(s => s.Id);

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
