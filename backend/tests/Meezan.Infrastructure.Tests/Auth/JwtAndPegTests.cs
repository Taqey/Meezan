using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Meezan.Domain.Entities;
using Meezan.Domain.Services;
using Meezan.Infrastructure.Identity;
using Meezan.WebApi.Auth;
using Microsoft.Extensions.Configuration;

namespace Meezan.Infrastructure.Tests.Auth;

public class JwtAndPegTests
{
    private static IConfiguration BuildConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "Meezan.Api",
                ["Jwt:Audience"] = "Meezan.Web",
                ["Jwt:SecretKey"] = "Test-Super-Secret-Key-At-Least-32-Bytes-Long!!",
                ["Jwt:AccessTokenMinutes"] = "30",
                ["Jwt:RefreshTokenDays"] = "14"
            })
            .Build();

    [Fact]
    public void CreateAccessToken_IncludesUserIdEmailAndDistinctRoles()
    {
        var svc = new JwtTokenService(BuildConfig());
        var user = new ApplicationUser
        {
            Id = "user-123",
            Email = "investor@meezan.eg",
            FullName = "أحمد علي"
        };

        var (token, expiresAt) = svc.CreateAccessToken(user, new[] { "User", "Admin", "User" });

        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.True(expiresAt > DateTime.UtcNow.AddMinutes(25));

        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("Meezan.Api", parsed.Issuer);
        Assert.Contains(parsed.Audiences, a => a == "Meezan.Web");
        Assert.Equal("user-123", parsed.Subject);
        var roles = parsed.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
        Assert.Equal(2, roles.Count);
        Assert.Contains("User", roles);
        Assert.Contains("Admin", roles);
    }

    [Fact]
    public void CreateRefreshToken_GeneratesUniquePlainAndDeterministicSha256Hash()
    {
        var svc = new JwtTokenService(BuildConfig());
        var r1 = svc.CreateRefreshToken();
        var r2 = svc.CreateRefreshToken();

        Assert.NotEqual(r1.PlainToken, r2.PlainToken);
        Assert.NotEqual(r1.TokenHash, r2.TokenHash);
        Assert.Equal(64, r1.TokenHash.Length); // SHA256 hex length
        Assert.Equal(r1.TokenHash, svc.HashToken(r1.PlainToken));
        Assert.True(r1.ExpiresAtUtc > DateTime.UtcNow.AddDays(13));
    }

    [Fact]
    public void RefreshToken_StateTransitions_RespectRevocationAndExpiry()
    {
        var active = new RefreshToken { ExpiresAtUtc = DateTime.UtcNow.AddDays(1), RevokedAtUtc = null };
        var revoked = new RefreshToken { ExpiresAtUtc = DateTime.UtcNow.AddDays(1), RevokedAtUtc = DateTime.UtcNow };
        var expired = new RefreshToken { ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1), RevokedAtUtc = null };

        Assert.True(active.IsActive);
        Assert.False(revoked.IsActive);
        Assert.True(revoked.IsRevoked);
        Assert.False(expired.IsActive);
        Assert.True(expired.IsExpired);
    }

    [Theory]
    [InlineData(15.0, 20.0, 0.75)]
    [InlineData(20.0, 10.0, 2.00)]
    [InlineData(12.5, 0.0, null)]
    [InlineData(12.5, -5.0, null)]
    [InlineData(-4.0, 15.0, null)]
    [InlineData(null, 15.0, null)]
    public void PegCalculator_HandlesPositiveZeroNegativeAndNullInputs(double? pe, double? growth, double? expected)
    {
        var result = PegCalculator.Compute(pe.HasValue ? (decimal)pe.Value : null, growth.HasValue ? (decimal)growth.Value : null);
        Assert.Equal(expected.HasValue ? (decimal)expected.Value : null, result);
    }
}
