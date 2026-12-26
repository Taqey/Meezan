namespace Meezan.Application.Features.Users.Queries.GetAdminPermissions;

public sealed record AdminPermissionsDto(
    string UserId,
    string Role,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);
