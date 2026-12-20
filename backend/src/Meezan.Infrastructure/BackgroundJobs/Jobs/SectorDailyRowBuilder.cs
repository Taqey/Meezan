using Meezan.Domain.Entities;
using Meezan.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.BackgroundJobs.Jobs;

internal static class SectorDailyRowBuilder
{
    public static List<SectorDaily> BuildRows(
        IEnumerable<Sector> sectors,
        IReadOnlyCollection<Stock> currentStocks,
        Dictionary<int, StockDailySnapshot> snapshotMap,
        Dictionary<int, StockDailySnapshot>? prevSnapshotsMap,
        DateOnly tradingDate,
        decimal usdEgpRate,
        string weightingMethod,
        ILogger logger)
    {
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
                        logger.LogWarning("Corporate action detected for {Ticker}: shares changed from {Old} to {New} with unadjusted price. Excluded for {Date}.",
                            stock.Ticker, prevSnap.SharesUsed, shares, tradingDate);
                        continue;
                    }
                }

                if (!price.HasValue || price.Value <= 0 || !shares.HasValue || shares.Value <= 0)
                    continue;

                decimal r_i;
                if (chgPct.HasValue)
                    r_i = chgPct.Value / 100m;
                else if (snap?.PrevClose.HasValue == true && snap.PrevClose.Value > 0)
                    r_i = (price.Value / snap.PrevClose.Value) - 1.0m;
                else
                    r_i = 0m;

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

        return results;
    }
}
