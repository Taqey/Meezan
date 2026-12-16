using System.Security.Cryptography;
using System.Text;
using Meezan.Application.Common.Interfaces.Caching;

namespace Meezan.Infrastructure.Identity;

public interface IOtpService
{
    string GenerateAndStore(string purpose, string channel, string identifier, string userId, TimeSpan? ttl = null);
    (bool Success, string? UserId, string? ErrorMessage) Verify(string purpose, string channel, string identifier, string code);
    string IssueOneTimeToken(string purpose, string payload, TimeSpan? ttl = null);
    string? PeekOneTimeToken(string purpose, string token);
    string? ConsumeOneTimeToken(string purpose, string token);
}
