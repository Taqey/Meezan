using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Features.Auth.Common.Models;
using Meezan.Domain.Entities.Users;

namespace Meezan.Application.Features.Auth.Common.Helpers;

public static class SessionStart
{
    /// <summary>Queues the refresh token on the unit of work; the caller saves.</summary>
    public static async Task<SessionDto> QueueAsync(IUnitOfWork work, ISessionTokens tokens, AccountUser user, IReadOnlyList<string> roles, Guid sessionId, DateTime now, CancellationToken cancellationToken)
    {
        var session = tokens.Create(user, roles, sessionId, now);
        work.Accounts.Add(RefreshToken.Create(user.Id, tokens.Hash(session.RefreshToken), sessionId, now, now + tokens.RefreshLifetime));
        return await work.Accounts.HasDetailsAsync(user.Id, cancellationToken) ? session : session with { NeedsDetails = true };
    }
}
