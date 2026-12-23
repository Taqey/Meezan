using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Account.ReadServices;

public interface IAccountReadService
{
    Task<AccountDto?> GetAccountAsync(string userId, CancellationToken cancellationToken = default);
    Task<UserSettingsDto?> GetSettingsAsync(string userId, CancellationToken cancellationToken = default);
}
