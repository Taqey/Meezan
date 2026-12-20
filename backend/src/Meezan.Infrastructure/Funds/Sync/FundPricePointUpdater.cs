using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Funds;
using Meezan.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Sync;

internal static class FundPricePointUpdater
{
    public static async Task UpdateFundAndHistoryAsync(
        Fund existingFund,
        SndukFundDto sndukFund,
        IFundRepository fundRepo,
        IFundPriceHistoryRepository priceRepo,
        ISndukFundClient sndukClient,
        DateTime nowCairoDate,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var price = FundSyncParsers.ParseDecimal(sndukFund.CurrentPrice);
        if (price.HasValue && price.Value > 0)
            existingFund.CurrentPrice = price.Value;

        if (sndukFund.DailyChange != null)
        {
            var dc = FundSyncParsers.ParseDecimal(sndukFund.DailyChange);
            if (dc.HasValue) existingFund.DailyChange = dc.Value;
        }

        if (sndukFund.Returns != null)
        {
            var r1m = FundSyncParsers.ParseDecimal(sndukFund.Returns.M1);
            if (r1m.HasValue) existingFund.Return1M = r1m.Value;
            var r3m = FundSyncParsers.ParseDecimal(sndukFund.Returns.M3);
            if (r3m.HasValue) existingFund.Return3M = r3m.Value;
            var r6m = FundSyncParsers.ParseDecimal(sndukFund.Returns.M6);
            if (r6m.HasValue) existingFund.Return6M = r6m.Value;
            var r1y = FundSyncParsers.ParseDecimal(sndukFund.Returns.Y1);
            if (r1y.HasValue) existingFund.Return1Y = r1y.Value;
            var r3y = FundSyncParsers.ParseDecimal(sndukFund.Returns.Y3);
            if (r3y.HasValue) existingFund.Return3Y = r3y.Value;
        }

        existingFund.PricesUpdatedAt = DateTime.UtcNow;
        fundRepo.Update(existingFund);

        if (!price.HasValue || price.Value <= 0) return;

        var parsedSourceDate = FundSyncParsers.ParseDateTime(sndukFund.UpdatedAt)?.Date;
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

        await AutoHealRecentAsync(existingFund, pointDate, priceRepo, sndukClient, logger, cancellationToken);
    }

    private static async Task AutoHealRecentAsync(
        Fund existingFund,
        DateTime pointDate,
        IFundPriceHistoryRepository priceRepo,
        ISndukFundClient sndukClient,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        try
        {
            var healPerf = await sndukClient.GetFundPerformanceAsync(existingFund.SndukId, "1M", cancellationToken);
            if (healPerf?.Data == null || healPerf.Data.Length == 0) return;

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
                    Change = FundSyncParsers.ParseDecimal(pt.Change),
                    Performance = FundSyncParsers.ParseDecimal(pt.Performance),
                    CreatedAt = DateTime.UtcNow
                });
                existingDatesSet.Add(d);
            }

            if (healMissing.Count > 0)
                await priceRepo.AddRangeAsync(healMissing, cancellationToken);
        }
        catch (Exception healEx)
        {
            logger.LogWarning(healEx, "Auto-heal recent prices failed for fund {Code}", existingFund.Code);
        }
    }
}
