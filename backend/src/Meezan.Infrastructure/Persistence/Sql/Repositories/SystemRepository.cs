using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Domain.App;
using Meezan.Domain.Market;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class SystemRepository(MeezanDbContext context) : ISystemRepository
{
    public Task<SystemSetting?> GetSettingAsync(string key, CancellationToken cancellationToken = default) =>
        context.SystemSettings.SingleOrDefaultAsync(x => x.Key == key, cancellationToken);

    public Task<JobSetting?> GetJobAsync(string name, CancellationToken cancellationToken = default) =>
        context.JobSettings.SingleOrDefaultAsync(x => x.Name == name, cancellationToken);

    public async Task<IReadOnlyList<JobSetting>> GetJobsAsync(CancellationToken cancellationToken = default) => await context.JobSettings.ToListAsync(cancellationToken);

    public Task<GoldQuote?> GetGoldAsync(byte karat, CancellationToken cancellationToken = default) =>
        context.GoldQuotes.SingleOrDefaultAsync(x => x.Karat == karat, cancellationToken);

    public Task<SupportMessage?> GetSupportMessageAsync(long id, CancellationToken cancellationToken = default) =>
        context.SupportMessages.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public void Add(SystemSetting setting) => context.Add(setting);

    public void Add(JobSetting job) => context.Add(job);

    public void Add(GoldQuote quote) => context.Add(quote);

    public void Add(LegalDocument document) => context.Add(document);

    public void Add(SupportMessage message) => context.Add(message);
}
