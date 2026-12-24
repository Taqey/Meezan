using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Auth.Helpers;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.GoogleLogin;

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
