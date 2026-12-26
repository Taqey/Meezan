using Meezan.Application.Common.Admin;
using Meezan.Application.Features.Users.Queries.GetAdminUsers;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Users;

internal sealed class AdminUserSqlRow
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

    public AdminUserRowDto ToDto(DateTimeOffset now)
    {
        var roles = string.IsNullOrWhiteSpace(RoleNames)
            ? Array.Empty<string>()
            : RoleNames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var fullName = string.Join(' ', new[] { FirstName, LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var isSuspended = LockoutEnd.HasValue && LockoutEnd.Value > now;
        return new(
            Id,
            Email,
            string.IsNullOrWhiteSpace(fullName) ? null : fullName,
            AdminPermissions.PrimaryRole(roles),
            EmailConfirmed,
            TwoFactorEnabled,
            isSuspended,
            CreatedAt);
    }
}
