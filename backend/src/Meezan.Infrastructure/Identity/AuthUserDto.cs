namespace Meezan.Infrastructure.Identity;

public sealed record AuthUserDto(
    string Id,
    string Email,
    string FullName,
    IList<string> Roles,
    bool TwoFactorEnabled,
    string? PhoneNumber,
    bool EmailConfirmed = true);
