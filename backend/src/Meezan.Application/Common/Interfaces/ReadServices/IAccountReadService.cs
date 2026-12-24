using Meezan.Application.Features.Users.Common.Dtos;
using Meezan.Application.Features.Users.Common.Models;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IAccountReadService
{
    Task<AccountDto?> GetAccountAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>True for an account moved from the old site that has not completed its details. Cached until it does.</summary>
    Task<bool> NeedsDetailsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Every expense, newest first, for the download.</summary>
    Task<IReadOnlyList<ExportedExpense>> GetAllExpensesAsync(string userId, CancellationToken cancellationToken = default);
    Task<UserSettingsDto?> GetSettingsAsync(string userId, CancellationToken cancellationToken = default);
}
