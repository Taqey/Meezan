using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.ChangePassword;

/// <summary>Ends every session except the one that asked.</summary>
public sealed class ChangePasswordCommandHandler(IUnitOfWork work, IUserAccounts accounts, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<ChangePasswordCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        var check = await accounts.CheckPasswordAsync(userId, request.Current);
        if (check == SecretCheck.LockedOut) return ApiResponse.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (check == SecretCheck.Wrong || !await accounts.ChangePasswordAsync(userId, request.Current, request.Next)) return ApiResponse.Refused(Messages.PasswordWrong, AccountCodes.WrongPassword);

        await work.Accounts.RevokeOtherSessionsAsync(userId, currentUser.SessionId, time.UtcNow(), cancellationToken);
        return ApiResponse.Success(Messages.PasswordChanged);
    }
}
