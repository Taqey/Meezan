using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.BackgroundJobs.Jobs;

/// <summary>
/// Read-only query store for <see cref="SectorDaily"/> latest snapshots and historical series.
/// </summary>
internal sealed class SectorDailyQueryStore
{
    private readonly ApplicationDbContext _db;

    public SectorDailyQueryStore(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<SectorDaily>> GetLatestPerSectorAsync(CancellationToken ct = default)
    {
        var latestDate = await _db.SectorDailies
            .MaxAsync(s => (DateOnly?)s.TradingDate, ct);

        if (!latestDate.HasValue) return [];

        return await _db.SectorDailies
            .AsNoTracking()
            .Include(s => s.Sector)
            .Where(s => s.TradingDate == latestDate.Value)
            .ToListAsync(ct);
    }

    public Task<SectorDaily?> GetLatestForSectorAsync(int sectorId, CancellationToken ct = default)
    {
        return _db.SectorDailies
            .AsNoTracking()
            .Include(s => s.Sector)
            .Where(s => s.SectorId == sectorId)
            .OrderByDescending(s => s.TradingDate)
            .FirstOrDefaultAsync(ct);
    }

    public Task<List<SectorDaily>> GetHistoryForSectorAsync(int sectorId, int maxDays = 30, CancellationToken ct = default)
    {
        return _db.SectorDailies
            .AsNoTracking()
            .Where(s => s.SectorId == sectorId)
            .OrderByDescending(s => s.TradingDate)
            .Take(maxDays)
            .ToListAsync(ct);
    }
}
