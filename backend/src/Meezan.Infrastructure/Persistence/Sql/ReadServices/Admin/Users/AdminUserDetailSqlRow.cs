using Meezan.Application.Common.Admin;
using Meezan.Application.Features.Users.Queries.GetAdminUser;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Users;

internal sealed class AdminUserDetailSqlRow
{
    public string Id { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? RoleNames { get; init; }
    public bool EmailConfirmed { get; init; }
    public bool TwoFactorEnabled { get; init; }
    public DateTimeOffset? LockoutEnd { get; init; }
    public DateTime CreatedAt { get; init; }
    public int ExpensesCount { get; init; }
    public int HoldingsCount { get; init; }
    public int SupportMessagesCount { get; init; }

    public AdminUserDetailDto ToDto(DateTimeOffset now)
    {
        var roles = string.IsNullOrWhiteSpace(RoleNames)
            ? Array.Empty<string>()
            : RoleNames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var isSuspended = LockoutEnd.HasValue && LockoutEnd.Value > now;
        return new(
            Id,
            Email,
            FirstName,
            LastName,
            AdminPermissions.PrimaryRole(roles),
            roles,
            EmailConfirmed,
            TwoFactorEnabled,
            isSuspended,
            LockoutEnd,
            CreatedAt,
            ExpensesCount,
            HoldingsCount,
            SupportMessagesCount);
    }
}
