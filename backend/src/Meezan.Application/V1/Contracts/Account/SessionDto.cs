namespace Meezan.Application.V1.Contracts.Account;

public sealed record SessionDto(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt);
