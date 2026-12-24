using Meezan.Domain.Enums.Users;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Account;

internal sealed class AccountRow
{
    public string Email { get; init; } = string.Empty;
    public bool TwoFactorEnabled { get; init; }
    /// <summary>Null when the details are not complete yet.</summary>
    public string? FirstName { get; init; }
    public string LastName { get; init; } = string.Empty;
    public int BirthYear { get; init; }
    public Gender Gender { get; init; }
    public int Dependants { get; init; }
    public bool? HasSecondIncome { get; init; }
}
