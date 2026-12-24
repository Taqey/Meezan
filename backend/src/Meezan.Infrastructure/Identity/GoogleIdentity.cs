using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Features.Auth.Common.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Meezan.Infrastructure.Identity;

/// <summary>Checks a Google id token here, with Google's published keys: signature, app, issuer and time.</summary>
/// <param name="keys">Google's keys, cached and refreshed by the library.</param>
public sealed class GoogleIdentity(GoogleOptions options, IConfigurationManager<OpenIdConnectConfiguration> keys, TimeProvider time) : IGoogleIdentity
{
    public const string Discovery = "https://accounts.google.com/.well-known/openid-configuration";

    private static readonly string[] Issuers = ["https://accounts.google.com", "accounts.google.com"];
    private static readonly JsonWebTokenHandler Handler = new();

    public bool IsOn => options.ClientIds.Length > 0;

    public async Task<GoogleProfile?> VerifyAsync(string idToken, CancellationToken cancellationToken = default)
    {
        if (!IsOn) return null;
        var google = await keys.GetConfigurationAsync(cancellationToken);
        var result = await Handler.ValidateTokenAsync(idToken, new TokenValidationParameters
        {
            ValidIssuers = Issuers,
            ValidAudiences = options.ClientIds,
            IssuerSigningKeys = google.SigningKeys,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            LifetimeValidator = (from, until, _, _) => until is { } end && end > Now.AddMinutes(-1) && (from ?? DateTime.MinValue) < Now.AddMinutes(1),
        });
        if (!result.IsValid) return null;

        var (subject, email) = (Text(result, "sub"), Text(result, "email"));
        if (subject is null || email is null || !string.Equals(Text(result, "email_verified"), "true", StringComparison.OrdinalIgnoreCase)) return null;
        return new(subject, email, OwnsEmail: email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) || Text(result, "hd") is not null);
    }

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    private static string? Text(TokenValidationResult result, string claim) => result.Claims.TryGetValue(claim, out var value) ? value?.ToString() : null;
}
