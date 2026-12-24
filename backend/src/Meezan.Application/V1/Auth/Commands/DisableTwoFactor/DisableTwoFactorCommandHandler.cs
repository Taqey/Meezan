using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.V1.Auth.Helpers;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.DisableTwoFactor;

public sealed class DisableTwoFactorCommandHandler(IUnitOfWork work, IUserAccounts accounts, ISessionTokens tokens, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<DisableTwoFactorCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DisableTwoFactorCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        if (await accounts.FindByIdAsync(userId) is not { TwoFactorEnabled: true }) return ApiResponse.Conflict(Messages.TwoFactorNotOn);

        var password = await accounts.CheckPasswordAsync(userId, request.Password);
        if (password == SecretCheck.LockedOut) return ApiResponse.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (password == SecretCheck.Wrong) return ApiResponse.Refused(Messages.PasswordWrong, AccountCodes.WrongPassword);

        var usedRecoveryCode = await RecoveryCodes.TryUseAsync(work, tokens, userId, request.Code, time.UtcNow(), cancellationToken);
        var code = usedRecoveryCode ? SecretCheck.Valid : await accounts.CheckAuthenticatorCodeAsync(userId, request.Code);
        if (code == SecretCheck.LockedOut) return ApiResponse.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (code == SecretCheck.Wrong) return ApiResponse.Refused(Messages.CodeWrong, AccountCodes.WrongCode);

        await accounts.SetTwoFactorAsync(userId, false);
        await work.Accounts.DeleteRecoveryCodesAsync(userId, cancellationToken);
        return ApiResponse.Success(Messages.TwoFactorOff);
    }
}
