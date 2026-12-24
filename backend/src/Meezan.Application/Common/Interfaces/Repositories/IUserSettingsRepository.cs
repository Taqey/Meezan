using Meezan.Domain.Entities.Users;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface IUserSettingsRepository
{
    Task<UserSettings?> GetAsync(string userId, CancellationToken cancellationToken = default);
    void Add(UserSettings settings);
}
