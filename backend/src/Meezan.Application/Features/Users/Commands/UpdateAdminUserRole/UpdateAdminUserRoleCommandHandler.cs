using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Users.Commands.UpdateAdminUserRole;

public sealed class UpdateAdminUserRoleCommandHandler(IUnitOfWork work, IUserAccounts accounts, ICurrentUser currentUser, TimeProvider time)
    : IRequestHandler<UpdateAdminUserRoleCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateAdminUserRoleCommand request, CancellationToken cancellationToken)
    {
        if (string.Equals(request.Id, currentUser.UserId, StringComparison.Ordinal))
            return ApiResponse.Failure(Messages.NotAllowed, ErrorType.Validation);

        var previous = await accounts.SetRoleAsync(request.Id, request.Role);
        if (previous is null)
            return ApiResponse.NotFound(Messages.NotFound);

        var normalized = AdminPermissions.NormalizeAssignableRole(request.Role);
        work.RecordChange(
            currentUser,
            time.UtcNow(),
            AuditEntities.User,
            request.Id,
            new { role = previous },
            new { role = normalized });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
