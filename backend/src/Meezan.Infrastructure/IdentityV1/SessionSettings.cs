namespace Meezan.Infrastructure.IdentityV1;

/// <summary>The <c>Session</c> section.</summary>
public sealed class SessionSettings
{
    public const string SectionName = "Session";
    public const string Issuer = "meezan";
    public const string Audience = "meezan-app";

    /// <summary>At least 32 bytes, base64. Never in a file under git.</summary>
    public string SigningKey { get; set; } = string.Empty;
    public int AccessMinutes { get; set; } = 15;
    public int RefreshDays { get; set; } = 60;

    public byte[] KeyBytes()
    {
        var bytes = Convert.FromBase64String(SigningKey);
        return bytes.Length >= 32 ? bytes : throw new InvalidOperationException($"{SectionName}:{nameof(SigningKey)} needs at least 32 bytes.");
    }
}
