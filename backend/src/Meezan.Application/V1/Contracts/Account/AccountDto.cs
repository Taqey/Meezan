namespace Meezan.Application.V1.Contracts.Account;

public sealed record AccountDto(
    string Email,
    bool TwoFactorEnabled,
    PersonalDetailsDto Details);
