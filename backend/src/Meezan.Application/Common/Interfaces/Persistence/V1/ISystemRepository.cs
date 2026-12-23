using Meezan.Domain.App;
using Meezan.Domain.Market;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface ISystemRepository
{
    Task<SystemSetting?> GetSettingAsync(string key, CancellationToken cancellationToken = default);
    Task<JobSetting?> GetJobAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JobSetting>> GetJobsAsync(CancellationToken cancellationToken = default);
    Task<GoldQuote?> GetGoldAsync(byte karat, CancellationToken cancellationToken = default);
    Task<SupportMessage?> GetSupportMessageAsync(long id, CancellationToken cancellationToken = default);
    void Add(SystemSetting setting);
    void Add(JobSetting job);
    void Add(GoldQuote quote);
    void Add(LegalDocument document);
    void Add(SupportMessage message);
}
