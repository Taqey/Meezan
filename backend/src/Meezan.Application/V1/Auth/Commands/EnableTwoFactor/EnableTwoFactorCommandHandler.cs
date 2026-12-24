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
using Meezan.Domain.Identity;

namespace Meezan.Application.V1.Auth.Commands.EnableTwoFactor;

public sealed class EnableTwoFactorCommandHandler(IUnitOfWork work, IUserAccounts accounts, ISessionTokens tokens, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<EnableTwoFactorCommand, ApiResponse<RecoveryCodesDto>>
{
    public async Task<ApiResponse<RecoveryCodesDto>> Handle(EnableTwoFactorCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        if (await accounts.FindByIdAsync(userId) is not { TwoFactorEnabled: false }) return ApiResponse<RecoveryCodesDto>.Conflict(Messages.TwoFactorAlreadyOn);

        var check = await accounts.CheckAuthenticatorCodeAsync(userId, request.Code);
        if (check == SecretCheck.LockedOut) return ApiResponse<RecoveryCodesDto>.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (check == SecretCheck.Wrong) return ApiResponse<RecoveryCodesDto>.Refused(Messages.CodeWrong, AccountCodes.WrongCode);

        var codes = RecoveryCodes.Generate();
        await work.ExecuteInTransactionAsync(async token =>
        {
            await work.Accounts.DeleteRecoveryCodesAsync(userId, token);
            foreach (var code in codes) work.Accounts.Add(RecoveryCode.Create(userId, RecoveryCodes.Hash(tokens, code), time.UtcNow()));
            await work.SaveChangesAsync(token);
            await accounts.SetTwoFactorAsync(userId, true);
        }, cancellationToken);
        return ApiResponse<RecoveryCodesDto>.Success(new(codes), Messages.TwoFactorOn);
    }
}
