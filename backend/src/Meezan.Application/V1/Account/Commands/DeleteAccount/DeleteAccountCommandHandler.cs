using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Account.Commands.DeleteAccount;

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
