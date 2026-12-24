using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Auth.Commands.Logout;

/// <summary>Holding the refresh token is enough: it works after the access token expired, and signing out twice is fine.</summary>
public sealed class LogoutCommandHandler(IUnitOfWork work, ISessionTokens tokens, TimeProvider time) : IRequestHandler<LogoutCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(request.RefreshToken) && await work.Accounts.GetRefreshTokenAsync(tokens.Hash(request.RefreshToken), cancellationToken) is { } stored)
        {
            await work.Accounts.RevokeRefreshTokensAsync(stored.UserId, stored.FamilyId, time.UtcNow(), cancellationToken);
        }

        return ApiResponse.Success(Messages.SignedOut);
    }
}
