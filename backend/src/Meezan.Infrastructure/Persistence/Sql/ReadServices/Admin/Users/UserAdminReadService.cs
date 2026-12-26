using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Users.Queries.GetAdminUser;
using Meezan.Application.Features.Users.Queries.GetAdminUsers;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Users;

internal sealed class UserAdminReadService(ISqlConnectionFactory connections, TimeProvider time) : IUserAdminReadService
{
    private const string FilteredSql = """
        FROM [identity].[Users] u
        LEFT JOIN [identity].[PersonalDetails] p ON p.UserId = u.Id
        WHERE (@Like IS NULL
               OR u.Email LIKE @Like ESCAPE '\'
               OR p.FirstName LIKE @Like ESCAPE '\'
               OR p.LastName LIKE @Like ESCAPE '\')
          AND (@Status IS NULL
               OR (@Status = 'suspended' AND u.LockoutEnd IS NOT NULL AND u.LockoutEnd > @Now)
               OR (@Status = 'active' AND (u.LockoutEnd IS NULL OR u.LockoutEnd <= @Now)))
          AND (@Role IS NULL
               OR (@Role = 'User' AND NOT EXISTS (SELECT 1 FROM [identity].[UserRoles] ur WHERE ur.UserId = u.Id))
               OR (@Role = 'SuperAdmin' AND EXISTS (
                    SELECT 1 FROM [identity].[UserRoles] ur
                    INNER JOIN [identity].[Roles] r ON r.Id = ur.RoleId
                    WHERE ur.UserId = u.Id AND r.Name IN ('SuperAdmin', 'Admin')))
               OR EXISTS (
                    SELECT 1 FROM [identity].[UserRoles] ur
                    INNER JOIN [identity].[Roles] r ON r.Id = ur.RoleId
                    WHERE ur.UserId = u.Id AND r.Name = @Role))
        """;

    private const string UsersSql = """
        SELECT u.Id,
               ISNULL(u.Email, '') AS Email,
               p.FirstName,
               p.LastName,
               (SELECT STRING_AGG(r.Name, ',')
                FROM [identity].[UserRoles] ur
                INNER JOIN [identity].[Roles] r ON r.Id = ur.RoleId
                WHERE ur.UserId = u.Id) AS RoleNames,
               u.EmailConfirmed,
               u.TwoFactorEnabled,
               u.LockoutEnd,
               u.CreatedAt
        """ + "\n" + FilteredSql + """

        ORDER BY u.CreatedAt DESC
        OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;

        SELECT COUNT(*)
        """ + "\n" + FilteredSql + ";";

    private const string UserSql = """
        SELECT u.Id,
               ISNULL(u.Email, '') AS Email,
               p.FirstName,
               p.LastName,
               (SELECT STRING_AGG(r.Name, ',')
                FROM [identity].[UserRoles] ur
                INNER JOIN [identity].[Roles] r ON r.Id = ur.RoleId
                WHERE ur.UserId = u.Id) AS RoleNames,
               u.EmailConfirmed,
               u.TwoFactorEnabled,
               u.LockoutEnd,
               u.CreatedAt,
               (SELECT COUNT(*) FROM money.Expenses e WHERE e.UserId = u.Id) AS ExpensesCount,
               (SELECT COUNT(*) FROM money.Holdings h WHERE h.UserId = u.Id) AS HoldingsCount,
               (SELECT COUNT(*) FROM app.SupportMessages m WHERE m.UserId = u.Id) AS SupportMessagesCount
        FROM [identity].[Users] u
        LEFT JOIN [identity].[PersonalDetails] p ON p.UserId = u.Id
        WHERE u.Id = @Id;
        """;

    public async Task<PageDto<AdminUserRowDto>> GetUsersAsync(
        string? q,
        string? role,
        string? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var now = time.GetUtcNow();
        var normalizedRole = string.IsNullOrWhiteSpace(role)
            ? null
            : role.Trim().Equals(AdminPermissions.LegacyAdmin, StringComparison.OrdinalIgnoreCase)
                ? AdminPermissions.SuperAdmin
                : role.Trim();
        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToLowerInvariant();

        await using var connection = await connections.OpenAsync(cancellationToken);
        var parameters = new
        {
            Like = LikePattern.Contains(q),
            Role = normalizedRole,
            Status = normalizedStatus,
            Now = now,
            Skip = (page - 1) * pageSize,
            Take = pageSize
        };
        await using var grid = await ReadSql.QueryManyAsync(connection, UsersSql, parameters, null, cancellationToken);
        var rows = (await grid.ReadAsync<AdminUserSqlRow>()).Select(x => x.ToDto(now)).ToList();
        return new(rows, page, pageSize, await grid.ReadSingleAsync<int>());
    }

    public async Task<AdminUserDetailDto?> GetUserAsync(string id, CancellationToken cancellationToken = default)
    {
        var now = time.GetUtcNow();
        await using var connection = await connections.OpenAsync(cancellationToken);
        return (await ReadSql.FirstAsync<AdminUserDetailSqlRow>(connection, UserSql, new { Id = id }, cancellationToken))?.ToDto(now);
    }
}
