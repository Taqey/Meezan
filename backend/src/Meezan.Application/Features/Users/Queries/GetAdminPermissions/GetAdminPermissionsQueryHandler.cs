using MediatR;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Users.Queries.GetAdminPermissions;

public sealed class GetAdminPermissionsQueryHandler(ICurrentUser currentUser, IUserAccounts accounts)
    : IRequestHandler<GetAdminPermissionsQuery, ApiResponse<AdminPermissionsDto>>
{
    public async Task<ApiResponse<AdminPermissionsDto>> Handle(GetAdminPermissionsQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(currentUser.UserId))
            return ApiResponse<AdminPermissionsDto>.Failure(Messages.SignInFirst, ErrorType.Unauthorized);

        var roles = await accounts.GetRolesAsync(currentUser.UserId);
        var primary = AdminPermissions.PrimaryRole(roles);
        var permissions = AdminPermissions.Resolve(roles);
        return ApiResponse<AdminPermissionsDto>.Success(new(currentUser.UserId, primary, roles, permissions), Messages.Done);
    }
}
