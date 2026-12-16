using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Repositories.SystemSettings;

public sealed class SiteSettingRepository : ISiteSettingRepository
{
    private readonly ApplicationDbContext _db;

    public SiteSettingRepository(ApplicationDbContext db) => _db = db;

    public Task<SystemSetting?> GetByKeyAsync(string key, CancellationToken ct = default) =>
        _db.SystemSettings.FirstOrDefaultAsync(s => s.Key == key, ct);

    public void Add(SystemSetting setting) => _db.SystemSettings.Add(setting);
    public void Remove(SystemSetting setting) => _db.SystemSettings.Remove(setting);
}
