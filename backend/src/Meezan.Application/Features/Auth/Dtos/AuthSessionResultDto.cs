namespace Meezan.Application.Features.Auth.Dtos;

public sealed record AuthSessionResultDto(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshExpiresAtUtc,
    AuthUserProfileDto User);
