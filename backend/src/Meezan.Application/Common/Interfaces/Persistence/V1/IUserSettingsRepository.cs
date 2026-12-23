using Meezan.Domain.App;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface IUserSettingsRepository
{
    Task<UserSettings?> GetAsync(string userId, CancellationToken cancellationToken = default);
    void Add(UserSettings settings);
}
