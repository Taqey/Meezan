namespace Meezan.Infrastructure.Identity;

public sealed record AuthSessionDto(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshExpiresAtUtc,
    AuthUserDto User);
