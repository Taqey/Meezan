using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Auth.Helpers;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.Refresh;

/// <summary>Every refresh token works once. Using an old one again means it was copied, so the whole session ends.</summary>
public sealed class RefreshCommandHandler(IUnitOfWork work, IUserAccounts accounts, ISessionTokens tokens, TimeProvider time) : IRequestHandler<RefreshCommand, ApiResponse<SessionDto>>
{
    public async Task<ApiResponse<SessionDto>> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        var now = time.UtcNow();
        if (await work.Accounts.GetRefreshTokenAsync(tokens.Hash(request.RefreshToken), cancellationToken) is not { } stored) return ApiResponse<SessionDto>.Unauthorized(Messages.SessionExpired);

        if (stored.RevokedAt is not null) await work.Accounts.RevokeRefreshTokensAsync(stored.UserId, stored.FamilyId, now, cancellationToken);
        if (!stored.IsActive(now) || await accounts.FindByIdAsync(stored.UserId) is not { } user) return ApiResponse<SessionDto>.Unauthorized(Messages.SessionExpired);

        stored.Revoke(now);
        var session = await SessionStart.QueueAsync(work, tokens, user, await accounts.GetRolesAsync(user.Id), stored.FamilyId, now, cancellationToken);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<SessionDto>.Success(session, Messages.Done);
    }
}
