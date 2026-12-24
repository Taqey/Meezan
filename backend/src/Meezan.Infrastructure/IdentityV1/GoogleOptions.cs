namespace Meezan.Infrastructure.IdentityV1;

/// <summary>The <c>Google</c> section. Client ids are public, there is no secret here.</summary>
public sealed class GoogleOptions
{
    public const string SectionName = "Google";

    /// <summary>The web client id the app asks a token for. Empty turns Google sign-in off.</summary>
    public string[] ClientIds { get; set; } = [];
}
