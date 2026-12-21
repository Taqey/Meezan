namespace Meezan.Application.Features.Auth.Dtos;

public sealed record AuthUserProfileDto(
    string Id,
    string Email,
    string FullName,
    IList<string> Roles,
    bool TwoFactorEnabled,
    string? PhoneNumber,
    bool EmailConfirmed = true);
