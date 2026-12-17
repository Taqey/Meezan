using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Fetches and appends missing historical NAV points for a fund across candidate timeframes.
/// </summary>
public sealed class FundPriceHistorySyncer
{
    public async Task SyncAsync(
        Fund fund,
        IFundPriceHistoryRepository priceRepo,
        ISndukFundClient sndukClient,
        int delaySeconds,
        CancellationToken cancellationToken = default)
    {
        var timeframes = new[] { "3Y", "1Y", "6M", "3M", "1M" };

        for (var i = 0; i < timeframes.Length; i++)
        {
            var timeframe = timeframes[i];
            var response = await sndukClient.GetFundPerformanceAsync(fund.SndukId, timeframe, cancellationToken);

            if (response != null)
            {
                var data = response.Data ?? [];
                if (data.Length > 0)
                {
                    var allExistingDates = (await priceRepo.GetByFundIdAsync(fund.Id, cancellationToken))
                        .Select(p => p.Date.Date)
                        .ToHashSet();
                    var newPoints = new List<FundPriceHistory>();

                    foreach (var point in data)
                    {
                        if (!DateTime.TryParse(point.Date, out var date)) continue;
                        if (!decimal.TryParse(point.Price, out var price)) continue;
                        if (price <= 0) continue;
                        if (allExistingDates.Contains(date.Date)) continue;

                        newPoints.Add(new FundPriceHistory
                        {
                            FundId = fund.Id,
                            Date = date.Date,
                            Price = price,
                            Change = FundSyncParsers.ParseDecimal(point.Change),
                            Performance = FundSyncParsers.ParseDecimal(point.Performance),
                            CreatedAt = DateTime.UtcNow
                        });
                        allExistingDates.Add(date.Date);
                    }

                    if (newPoints.Count > 0)
                    {
                        await priceRepo.AddRangeAsync(newPoints, cancellationToken);
                    }

                    break;
                }
            }

            if (i < timeframes.Length - 1)
            {
                await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken);
            }
        }
    }
}
