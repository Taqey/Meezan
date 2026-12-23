namespace Meezan.Application.V1.Contracts.Account;

public sealed record TwoFactorSetupDto(
    string Key,
    string Uri);
