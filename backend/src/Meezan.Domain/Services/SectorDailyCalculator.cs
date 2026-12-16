using System.Text.Json;
using Meezan.Domain.Entities;

namespace Meezan.Domain.Services;

/// <summary>
/// Pure domain calculator for daily sector weighted returns, coverage, and top contributors.
/// </summary>
public static class SectorDailyCalculator
{
    public static SectorDaily ComputeSectorDaily(
        int sectorId,
        DateOnly tradingDate,
        int stocksTotal,
        decimal totalSectorMarketCap,
        decimal potentialWeightSum,
        IReadOnlyList<SectorStockCalcItem> validItems,
        string weightingMethod)
    {
        int stocksUsed = validItems.Count;
        int advancers = validItems.Count(i => i.ChangePct > 0m);
        int decliners = validItems.Count(i => i.ChangePct < 0m);
        int unchanged = validItems.Count(i => i.ChangePct == 0m);

        if (stocksUsed == 0 || potentialWeightSum <= 0)
        {
            return new SectorDaily
            {
                SectorId = sectorId,
                TradingDate = tradingDate,
                ChangePct = null,
                ChangePctUncapped = null,
                TotalMarketCap = totalSectorMarketCap,
                Advancers = 0,
                Decliners = 0,
                Unchanged = 0,
                StocksUsed = 0,
                StocksTotal = stocksTotal,
                CoveragePct = 0m,
                Approximate = true,
                ShareOfWeightRose = 0m,
                TopContributorsJson = "[]",
                MethodUsed = weightingMethod,
                ComputedAt = DateTime.UtcNow
            };
        }

        decimal sumMarketValues = 0m;
        decimal sumWeightedReturn = 0m;
        decimal weightRoseSum = 0m;
        var contributors = new List<SectorContributorItem>(validItems.Count);

        foreach (var item in validItems)
        {
            decimal stockMv = item.RawWeight;
            sumMarketValues += stockMv;
            decimal itemContrib = stockMv * item.ChangePct;
            sumWeightedReturn += itemContrib;

            if (item.ChangePct > 0m)
            {
                weightRoseSum += stockMv;
            }

            decimal weightPct = potentialWeightSum > 0 ? (stockMv / potentialWeightSum) * 100m : 0m;

            contributors.Add(new SectorContributorItem(
                Stock: item.Ticker,
                Weight: Math.Round(weightPct, 2),
                Change: Math.Round(item.ChangePct, 2),
                Contribution: potentialWeightSum > 0 ? Math.Round(itemContrib / potentialWeightSum, 4) : 0m));
        }

        decimal? sectorChange = sumMarketValues > 0
            ? Math.Round(sumWeightedReturn / sumMarketValues, 2)
            : null;

        var top3 = contributors
            .OrderByDescending(c => Math.Abs(c.Contribution))
            .Take(3)
            .ToList();

        decimal coveragePct = stocksTotal > 0
            ? Math.Round(((decimal)stocksUsed / stocksTotal) * 100m, 2)
            : 100m;

        bool approximate = coveragePct < 70m;
        decimal shareOfWeightRose = sumMarketValues > 0
            ? Math.Round((weightRoseSum / sumMarketValues) * 100m, 2)
            : 0m;

        return new SectorDaily
        {
            SectorId = sectorId,
            TradingDate = tradingDate,
            ChangePct = sectorChange,
            ChangePctUncapped = sectorChange,
            TotalMarketCap = Math.Round(totalSectorMarketCap, 2),
            Advancers = advancers,
            Decliners = decliners,
            Unchanged = unchanged,
            StocksUsed = stocksUsed,
            StocksTotal = stocksTotal,
            CoveragePct = coveragePct,
            Approximate = approximate,
            ShareOfWeightRose = shareOfWeightRose,
            TopContributorsJson = JsonSerializer.Serialize(top3),
            MethodUsed = weightingMethod,
            ComputedAt = DateTime.UtcNow
        };
    }
}
