using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.BackgroundJobs.Jobs;

internal static class SectorDailyPersistenceHelper
{
    public static async Task UpsertAsync(
        ApplicationDbContext db,
        IReadOnlyCollection<SectorDaily> rows,
        CancellationToken ct)
    {
        foreach (var row in rows)
        {
            var existing = await db.SectorDailies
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
                db.SectorDailies.Add(row);
            }
        }

        await db.SaveChangesAsync(ct);
    }
}
