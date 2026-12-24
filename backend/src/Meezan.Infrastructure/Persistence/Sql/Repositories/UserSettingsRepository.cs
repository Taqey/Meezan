using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class UserSettingsRepository(MeezanDbContext context) : IUserSettingsRepository
{
    public Task<UserSettings?> GetAsync(string userId, CancellationToken cancellationToken = default) =>
        context.UserSettings.SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public void Add(UserSettings settings) => context.Add(settings);
}
