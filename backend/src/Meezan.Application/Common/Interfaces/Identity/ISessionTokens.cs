using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Common.Interfaces.Identity;

/// <summary>Signs and reads tokens. It stores nothing.</summary>
public interface ISessionTokens
{
    TimeSpan RefreshLifetime { get; }

    /// <summary>A signed access token and a new random refresh token. Only the hash of the second one is ever stored.</summary>
    SessionDto Create(AccountUser user, IReadOnlyList<string> roles, Guid sessionId, DateTime now);
    string Hash(string secret);

    /// <summary>Proves that the password step passed; good for a few minutes.</summary>
    string CreateChallenge(string userId);
    string? ReadChallenge(string challenge);
}
