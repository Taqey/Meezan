using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Users.Commands.DeleteAccount;

public sealed class DeleteAccountCommandHandler(IUnitOfWork work, IUserAccounts accounts, ICurrentUser currentUser) : IRequestHandler<DeleteAccountCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        if (await accounts.FindByIdAsync(userId) is null) return ApiResponse.Unauthorized(Messages.SessionExpired);

        var check = await accounts.CheckPasswordAsync(userId, request.Password);
        if (check == SecretCheck.LockedOut) return ApiResponse.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (check == SecretCheck.Wrong) return ApiResponse.Refused(Messages.PasswordWrong, AccountCodes.WrongPassword);

        await work.Accounts.DeleteUserAsync(userId, cancellationToken);
        return ApiResponse.Success(Messages.AccountDeleted);
    }
}
