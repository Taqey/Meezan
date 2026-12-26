namespace Meezan.Application.Features.Users.Queries.GetAdminUser;

public sealed record AdminUserDetailDto(
    string Id,
    string Email,
    string? FirstName,
    string? LastName,
    string Role,
    IReadOnlyList<string> Roles,
    bool EmailConfirmed,
    bool TwoFactorEnabled,
    bool IsSuspended,
    DateTimeOffset? LockoutEnd,
    DateTime CreatedAt,
    int ExpensesCount,
    int HoldingsCount,
    int SupportMessagesCount);
