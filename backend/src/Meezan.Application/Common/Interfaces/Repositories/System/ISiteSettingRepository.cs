using Meezan.Domain.Entities;

namespace Meezan.Application.Common.Interfaces.Repositories.System;

public interface ISiteSettingRepository
{
    Task<SystemSetting?> GetByKeyAsync(string key, CancellationToken ct = default);
    void Add(SystemSetting setting);
    void Remove(SystemSetting setting);
}
