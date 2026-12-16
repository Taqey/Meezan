using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.BackgroundJobs.Jobs;

internal sealed class SectorDailySettingsStore
{
    public const string UsdEgpRateKey = "USD_EGP_RATE";
    public const string WeightingMethodKey = "SECTOR_CHANGE_WEIGHTING";
    public const string ExternalSectorPullKey = "EXTERNAL_SECTOR_PULL_ENABLED";

    public const decimal DefaultUsdEgpRate = 55.35m;
    public const string DefaultWeightingMethod = "marketCap";

    private readonly ApplicationDbContext _db;

    public SectorDailySettingsStore(ApplicationDbContext db) => _db = db;

    public async Task<decimal> GetUsdEgpRateAsync(CancellationToken ct = default)
    {
        var setting = await _db.SystemSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == UsdEgpRateKey, ct);
        return setting != null && decimal.TryParse(setting.Value, out var val) && val > 0 ? val : DefaultUsdEgpRate;
    }

    public async Task SetUsdEgpRateAsync(decimal rate, CancellationToken ct = default)
        => await UpsertSettingAsync(UsdEgpRateKey, rate.ToString("F4"), "USD to EGP exchange rate for market cap weighting", ct);

    public async Task<string> GetWeightingMethodAsync(CancellationToken ct = default)
    {
        var setting = await _db.SystemSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == WeightingMethodKey, ct);
        return setting != null && !string.IsNullOrWhiteSpace(setting.Value) ? setting.Value.Trim() : DefaultWeightingMethod;
    }

    public async Task SetWeightingMethodAsync(string method, CancellationToken ct = default)
        => await UpsertSettingAsync(WeightingMethodKey, method.Trim(), "Sector daily change weighting: marketCap | displayedWeight", ct);

    public async Task<bool> IsExternalSectorPullEnabledAsync(CancellationToken ct = default)
    {
        var setting = await _db.SystemSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == ExternalSectorPullKey, ct);
        return setting != null && bool.TryParse(setting.Value, out var enabled) && enabled;
    }

    public async Task SetExternalSectorPullEnabledAsync(bool enabled, CancellationToken ct = default)
        => await UpsertSettingAsync(ExternalSectorPullKey, enabled.ToString().ToLowerInvariant(), "Flag to enable/disable external Mubasher sector quotes scraping", ct);

    private async Task UpsertSettingAsync(string key, string value, string description, CancellationToken ct)
    {
        var setting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Key == key, ct);
        if (setting == null)
        {
            _db.SystemSettings.Add(new SystemSetting
            {
                Key = key,
                Value = value,
                Description = description,
                UpdatedAt = DateTime.UtcNow
            });
        }
        else
        {
            setting.Value = value;
            setting.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync(ct);
    }
}
