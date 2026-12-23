using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Auth.Commands.Logout;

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
