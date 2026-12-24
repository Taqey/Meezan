using MediatR;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Helpers;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler(IUnitOfWork work, IUserAccounts accounts, ISessionTokens tokens, IAccountEmails emails, TimeProvider time) : IRequestHandler<LoginCommand, ApiResponse<LoginResultDto>>
{
    public async Task<ApiResponse<LoginResultDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        if (await accounts.FindByEmailAsync(request.Body.Email) is not { } user) return ApiResponse<LoginResultDto>.Failure(Messages.LoginFailed);

        var check = await accounts.CheckPasswordAsync(user.Id, request.Body.Password);
        if (check == SecretCheck.LockedOut) return ApiResponse<LoginResultDto>.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (check == SecretCheck.Wrong) return ApiResponse<LoginResultDto>.Failure(Messages.LoginFailed);

        if (!user.EmailConfirmed)
        {
            await emails.SendAsync(AccountEmail.Verify, user.Email, await accounts.CreateEmailCodeAsync(user.Id, EmailCodePurpose.VerifyEmail), cancellationToken);
            return ApiResponse<LoginResultDto>.Success(new(EmailUnverified: true), Messages.VerifyEmailFirst);
        }

        if (user.TwoFactorEnabled) return ApiResponse<LoginResultDto>.Success(new(ChallengeToken: tokens.CreateChallenge(user.Id)), Messages.Done);

        var session = await SessionStart.QueueAsync(work, tokens, user, await accounts.GetRolesAsync(user.Id), Guid.CreateVersion7(), time.UtcNow(), cancellationToken);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<LoginResultDto>.Success(new(session), Messages.Done);
    }
}
