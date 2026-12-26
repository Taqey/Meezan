namespace Meezan.Application.Features.Users.Queries.GetAdminUsers;

public sealed record AdminUserRowDto(
    string Id,
    string Email,
    string? FullName,
    string Role,
    bool EmailConfirmed,
    bool TwoFactorEnabled,
    bool IsSuspended,
    DateTime CreatedAt);
