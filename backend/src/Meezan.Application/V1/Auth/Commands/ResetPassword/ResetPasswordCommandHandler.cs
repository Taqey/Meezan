using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Auth.Helpers;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.ResetPassword;

/// <summary>Ends every open session. With two-step verification on, no session comes back: an email code never replaces the second step.</summary>
public sealed class ResetPasswordCommandHandler(IUnitOfWork work, IUserAccounts accounts, ISessionTokens tokens, TimeProvider time) : IRequestHandler<ResetPasswordCommand, ApiResponse<SessionDto>>
{
    public async Task<ApiResponse<SessionDto>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var now = time.UtcNow();
        if (await accounts.FindByEmailAsync(request.Email) is not { } user || !await accounts.ResetPasswordAsync(user.Id, request.ResetToken, request.Password))
        {
            return ApiResponse<SessionDto>.Refused(Messages.CodeWrong, AccountCodes.WrongCode);
        }

        await work.Accounts.RevokeRefreshTokensAsync(user.Id, null, now, cancellationToken);
        if (user.TwoFactorEnabled) return ApiResponse<SessionDto>.Success(null!, Messages.PasswordChangedSignIn);

        var session = await SessionStart.QueueAsync(work, tokens, user, await accounts.GetRolesAsync(user.Id), Guid.CreateVersion7(), now, cancellationToken);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<SessionDto>.Success(session, Messages.PasswordChanged);
    }
}
