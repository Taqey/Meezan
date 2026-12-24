using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Features.Auth.Common.Helpers;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.TwoFactorLogin;

public sealed class TwoFactorLoginCommandHandler(IUnitOfWork work, IUserAccounts accounts, ISessionTokens tokens, TimeProvider time) : IRequestHandler<TwoFactorLoginCommand, ApiResponse<SessionDto>>
{
    public async Task<ApiResponse<SessionDto>> Handle(TwoFactorLoginCommand request, CancellationToken cancellationToken)
    {
        var now = time.UtcNow();
        if (tokens.ReadChallenge(request.Body.ChallengeToken) is not { } userId || await accounts.FindByIdAsync(userId) is not { TwoFactorEnabled: true } user)
        {
            return ApiResponse<SessionDto>.Unauthorized(Messages.SessionExpired);
        }

        var usedRecoveryCode = await RecoveryCodes.TryUseAsync(work, tokens, userId, request.Body.Code, now, cancellationToken);
        if (!usedRecoveryCode)
        {
            var check = await accounts.CheckAuthenticatorCodeAsync(userId, request.Body.Code);
            if (check == SecretCheck.LockedOut) return ApiResponse<SessionDto>.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
            if (check == SecretCheck.Wrong) return ApiResponse<SessionDto>.Refused(Messages.CodeWrong, AccountCodes.WrongCode);
        }

        var session = await SessionStart.QueueAsync(work, tokens, user, await accounts.GetRolesAsync(userId), Guid.CreateVersion7(), now, cancellationToken);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<SessionDto>.Success(session, Messages.Done);
    }
}
