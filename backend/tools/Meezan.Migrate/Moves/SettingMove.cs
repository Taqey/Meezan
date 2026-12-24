using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Domain.Entities.Assistant;
using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Migrate.Old;
using Meezan.Seed.Reference;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Meezan.Migrate.Moves;

/// <summary>Rates the admin set, and which jobs were on.</summary>
internal sealed class SettingMove(MeezanDbContext context, MoveReport report, DateTime now)
{
    private static readonly Dictionary<string, string> Jobs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["LiveDaily"] = SyncNames.Quotes,
        ["MarketSnapshots"] = SyncNames.Indices,
        ["SlowQuarterly"] = SyncNames.Accounts
    };

    public async Task RunAsync(OldDatabase old, CancellationToken cancellationToken)
    {
        await MoveRatesAsync(old, cancellationToken);
        var known = await context.JobSettings.Select(x => x.Name).ToListAsync(cancellationToken);
        foreach (var job in old.Jobs)
        {
            if (!Jobs.TryGetValue(job.JobKey, out var name))
            {
                report.Leave($"Job {job.JobKey}: no such job in the new API.");
                continue;
            }

            if (known.Contains(name)) continue;
            context.Add(new JobSetting { Name = name, IsEnabled = job.Enabled, Schedule = JobCatalog.Find(name)!.DefaultSchedule, UpdatedAt = now });
            report.Count("job settings");
        }
    }

    private async Task MoveRatesAsync(OldDatabase old, CancellationToken cancellationToken)
    {
        var assumptions = await context.Assumptions.ToDictionaryAsync(x => x.Key, cancellationToken);
        var settings = old.Settings.DistinctBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
        foreach (var (setting, key) in AssumptionSettings.All.Where(x => settings.ContainsKey(x.Setting)))
        {
            if (!decimal.TryParse(settings[setting], NumberStyles.Number, CultureInfo.InvariantCulture, out var value) || value is < 0 or > 1000)
            {
                report.Leave($"Setting {setting}: not a rate.");
                continue;
            }

            if (!assumptions.TryGetValue(key, out var assumption))
            {
                assumption = assumptions[key] = new Assumption { Key = key };
                context.Add(assumption);
            }
            else if (assumption.Value == value || assumption.UpdatedBy is not null)
            {
                continue;
            }

            (assumption.Value, assumption.AsOf, assumption.Source, assumption.UpdatedAt) = (value, DateOnly.FromDateTime(now), $"Old settings, {setting}", now);
            report.Count("rates");
        }

        var used = AssumptionSettings.All.Select(x => x.Setting).ToHashSet();
        foreach (var setting in settings.Keys.Where(x => !used.Contains(x)).Order(StringComparer.Ordinal)) report.Leave($"Setting {setting}: nothing in the new API reads it.");
    }
}
