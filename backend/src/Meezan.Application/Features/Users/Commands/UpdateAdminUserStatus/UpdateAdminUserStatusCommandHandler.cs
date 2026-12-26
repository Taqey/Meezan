using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Users.Commands.UpdateAdminUserStatus;

public sealed class UpdateAdminUserStatusCommandHandler(IUnitOfWork work, IUserAccounts accounts, ICurrentUser currentUser, TimeProvider time)
    : IRequestHandler<UpdateAdminUserStatusCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateAdminUserStatusCommand request, CancellationToken cancellationToken)
    {
        if (string.Equals(request.Id, currentUser.UserId, StringComparison.Ordinal))
            return ApiResponse.Failure(Messages.NotAllowed, ErrorType.Validation);

        if (!await accounts.SetSuspendedAsync(request.Id, request.Suspended))
            return ApiResponse.NotFound(Messages.NotFound);

        work.RecordChange(
            currentUser,
            time.UtcNow(),
            AuditEntities.User,
            request.Id,
            new { suspended = !request.Suspended },
            new { suspended = request.Suspended });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
