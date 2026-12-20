using System.Security.Cryptography;
using System.Text;

namespace Meezan.Infrastructure.Identity;

internal static class OAuthPkceHelper
{
    public static string CreateRandomUrlSafe(int bytesCount)
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(bytesCount))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

    public static string CreateCodeChallenge(string codeVerifier)
        => Convert.ToBase64String(SHA256.HashData(Encoding.ASCII.GetBytes(codeVerifier)))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

    public static string ToConfigPrefix(string provider) => provider.ToLowerInvariant() switch
    {
        "google" => "Google",
        "facebook" => "Facebook",
        "twitter" => "Twitter",
        _ => provider
    };

    public static string GetDisplayName(string provider) => provider.ToLowerInvariant() switch
    {
        "google" => "Google",
        "facebook" => "Facebook",
        "twitter" => "Twitter (X)",
        _ => provider
    };
}
