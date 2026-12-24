using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Features.Auth.Common.Helpers;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.GoogleLogin;

/// <summary>Signs in or signs up. A new account has no details yet, so its session asks for them and for the terms.</summary>
public sealed class GoogleLoginCommandHandler(IUnitOfWork work, IUserAccounts accounts, IGoogleIdentity google, ISessionTokens tokens, TimeProvider time) : IRequestHandler<GoogleLoginCommand, ApiResponse<LoginResultDto>>
{
    public async Task<ApiResponse<LoginResultDto>> Handle(GoogleLoginCommand request, CancellationToken cancellationToken)
    {
        if (!google.IsOn) return ApiResponse<LoginResultDto>.Failure(Messages.GoogleOff);
        if (await google.VerifyAsync(request.Body.IdToken, cancellationToken) is not { } profile) return ApiResponse<LoginResultDto>.Failure(Messages.GoogleFailed);

        var user = await accounts.FindByGoogleAsync(profile.Subject);
        if (user is null)
        {
            var known = await accounts.FindByEmailAsync(profile.Email);
            // Only the mailbox's own provider may open an account that somebody made with a password.
            if (known is { EmailConfirmed: true } && !profile.OwnsEmail) return ApiResponse<LoginResultDto>.Failure(Messages.GoogleUsePassword);
            await work.ExecuteInTransactionAsync(async token => user = await GoogleJoin.RunAsync(work, accounts, known, profile, token), cancellationToken);
        }

        if (user!.TwoFactorEnabled) return ApiResponse<LoginResultDto>.Success(new(ChallengeToken: tokens.CreateChallenge(user.Id)), Messages.Done);

        var session = await SessionStart.QueueAsync(work, tokens, user, await accounts.GetRolesAsync(user.Id), Guid.CreateVersion7(), time.UtcNow(), cancellationToken);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<LoginResultDto>.Success(new(session), Messages.Done);
    }
}
