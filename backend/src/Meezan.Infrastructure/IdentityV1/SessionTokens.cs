using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Features.Auth.Common.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Meezan.Infrastructure.IdentityV1;

internal sealed class SessionTokens(SessionSettings options, IDataProtectionProvider protection) : ISessionTokens
{
    private const int RefreshBytes = 32;
    private static readonly TimeSpan ChallengeLifetime = TimeSpan.FromMinutes(5);
    private static readonly JsonWebTokenHandler Handler = new();

    private readonly SigningCredentials _credentials = new(new SymmetricSecurityKey(options.KeyBytes()), SecurityAlgorithms.HmacSha256);
    private readonly ITimeLimitedDataProtector _challenges = protection.CreateProtector("meezan.login-challenge").ToTimeLimitedDataProtector();

    public TimeSpan RefreshLifetime => TimeSpan.FromDays(options.RefreshDays);

    public SessionDto Create(AccountUser user, IReadOnlyList<string> roles, Guid sessionId, DateTime now)
    {
        var expires = now.AddMinutes(options.AccessMinutes);
        var token = Handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = SessionSettings.Issuer,
            Audience = SessionSettings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            SigningCredentials = _credentials,
            Subject = new ClaimsIdentity([new("sub", user.Id), new("sid", sessionId.ToString()), .. roles.Select(role => new Claim("role", role))]),
        });
        return new(token, Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(RefreshBytes)), expires);
    }

    public string Hash(string secret) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));

    public string CreateChallenge(string userId) => _challenges.Protect(userId, ChallengeLifetime);

    public string? ReadChallenge(string challenge)
    {
        try
        {
            return _challenges.Unprotect(challenge);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
