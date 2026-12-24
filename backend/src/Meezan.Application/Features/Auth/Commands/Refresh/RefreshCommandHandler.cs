using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Features.Auth.Common.Helpers;

namespace Meezan.Application.Features.Auth.Commands.Refresh;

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
