using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace Meezan.FunctionalTests.Support;

/// <summary>Stands in for Google: it signs tokens, and the API gets its public key instead of Google's.</summary>
public static class GoogleTokens
{
    public const string ClientId = "meezan-test.apps.googleusercontent.com";

    private static readonly RsaSecurityKey Key = new(RSA.Create(2048)) { KeyId = "test" };

    public static IConfigurationManager<OpenIdConnectConfiguration> Keys { get; } = Published();

    public static string Create(DateTime now, string subject, string email, bool isConfirmed = true, string? workspace = null, string audience = ClientId, string issuer = "https://accounts.google.com", int minutes = 60, bool isForged = false)
    {
        var claims = new Dictionary<string, object> { ["sub"] = subject, ["email"] = email, ["email_verified"] = isConfirmed };
        if (workspace is not null) claims["hd"] = workspace;
        var key = isForged ? new RsaSecurityKey(RSA.Create(2048)) { KeyId = "test" } : Key;
        return new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false }.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer, Audience = audience, Claims = claims, IssuedAt = now.AddMinutes(minutes - 60), NotBefore = now.AddMinutes(minutes - 60), Expires = now.AddMinutes(minutes),
            SigningCredentials = new(key, SecurityAlgorithms.RsaSha256),
        });
    }

    private static StaticConfigurationManager<OpenIdConnectConfiguration> Published()
    {
        var google = new OpenIdConnectConfiguration();
        google.SigningKeys.Add(new RsaSecurityKey(Key.Rsa.ExportParameters(false)) { KeyId = "test" });
        return new(google);
    }
}
