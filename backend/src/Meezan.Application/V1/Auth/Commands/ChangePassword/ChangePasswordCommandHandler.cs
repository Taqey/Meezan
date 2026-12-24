using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.ChangePassword;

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
