using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Meezan.Infrastructure.Files;

/// <summary>Minimal pure-.NET AWS Signature Version 4 signer for S3-compatible object storage (Cloudflare R2).</summary>
public static class AwsSigV4Signer
{
    public const string DefaultRegion = "auto";
    public const string DefaultService = "s3";
    public const string Algorithm = "AWS4-HMAC-SHA256";
    public const string EmptyPayloadHash = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";
    private const string UnsignedPayload = "UNSIGNED-PAYLOAD";

    public static void SignRequest(
        HttpRequestMessage request,
        string accessKeyId,
        string secretAccessKey,
        ReadOnlySpan<byte> payload,
        DateTimeOffset utcNow,
        string region = DefaultRegion,
        string service = DefaultService)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.RequestUri is null)
            throw new ArgumentException("Request URI must be set before signing.", nameof(request));

        var payloadHash = payload.IsEmpty ? EmptyPayloadHash : ComputeSha256Hex(payload);
        var amzDate = utcNow.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        var dateStamp = utcNow.ToUniversalTime().ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        var host = FormatHost(request.RequestUri);

        request.Headers.Host = host;
        request.Headers.Remove("x-amz-date");
        request.Headers.Remove("x-amz-content-sha256");
        request.Headers.Remove("Authorization");
        request.Headers.TryAddWithoutValidation("x-amz-date", amzDate);
        request.Headers.TryAddWithoutValidation("x-amz-content-sha256", payloadHash);

        var canonicalUri = EncodeCanonicalPath(request.RequestUri.AbsolutePath);
        var canonicalQuery = BuildCanonicalQueryString(request.RequestUri.Query);
        const string signedHeaders = "host;x-amz-content-sha256;x-amz-date";
        var canonicalHeaders =
            $"host:{host}\n" +
            $"x-amz-content-sha256:{payloadHash}\n" +
            $"x-amz-date:{amzDate}\n";

        var canonicalRequest =
            $"{request.Method.Method}\n" +
            $"{canonicalUri}\n" +
            $"{canonicalQuery}\n" +
            $"{canonicalHeaders}\n" +
            $"{signedHeaders}\n" +
            $"{payloadHash}";

        var credentialScope = $"{dateStamp}/{region}/{service}/aws4_request";
        var stringToSign =
            $"{Algorithm}\n" +
            $"{amzDate}\n" +
            $"{credentialScope}\n" +
            $"{ComputeSha256Hex(Encoding.UTF8.GetBytes(canonicalRequest))}";

        var signingKey = DeriveSigningKey(secretAccessKey, dateStamp, region, service);
        var signature = ComputeHmacSha256Hex(signingKey, stringToSign);
        var authorization = $"{Algorithm} Credential={accessKeyId}/{credentialScope}, SignedHeaders={signedHeaders}, Signature={signature}";
        request.Headers.TryAddWithoutValidation("Authorization", authorization);
    }

    public static Uri CreatePresignedGetUrl(
        Uri objectUri,
        string accessKeyId,
        string secretAccessKey,
        DateTimeOffset utcNow,
        TimeSpan expiresIn,
        string region = DefaultRegion,
        string service = DefaultService)
    {
        ArgumentNullException.ThrowIfNull(objectUri);

        var expiresSeconds = (int)Math.Clamp(expiresIn.TotalSeconds, 1, 7 * 24 * 60 * 60);
        var amzDate = utcNow.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        var dateStamp = utcNow.ToUniversalTime().ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        var host = FormatHost(objectUri);
        var credentialScope = $"{dateStamp}/{region}/{service}/aws4_request";
        var canonicalUri = EncodeCanonicalPath(objectUri.AbsolutePath);

        var queryPairs = new List<(string Key, string Value)>
        {
            ("X-Amz-Algorithm", Algorithm),
            ("X-Amz-Credential", $"{accessKeyId}/{credentialScope}"),
            ("X-Amz-Date", amzDate),
            ("X-Amz-Expires", expiresSeconds.ToString(CultureInfo.InvariantCulture)),
            ("X-Amz-SignedHeaders", "host"),
        };

        var canonicalQuery = string.Join(
            '&',
            queryPairs
                .Select(p => (Key: EncodeUriComponent(p.Key), Value: EncodeUriComponent(p.Value)))
                .OrderBy(p => p.Key, StringComparer.Ordinal)
                .ThenBy(p => p.Value, StringComparer.Ordinal)
                .Select(p => $"{p.Key}={p.Value}"));

        var canonicalRequest =
            $"GET\n" +
            $"{canonicalUri}\n" +
            $"{canonicalQuery}\n" +
            $"host:{host}\n\n" +
            $"host\n" +
            $"{UnsignedPayload}";

        var stringToSign =
            $"{Algorithm}\n" +
            $"{amzDate}\n" +
            $"{credentialScope}\n" +
            $"{ComputeSha256Hex(Encoding.UTF8.GetBytes(canonicalRequest))}";

        var signingKey = DeriveSigningKey(secretAccessKey, dateStamp, region, service);
        var signature = ComputeHmacSha256Hex(signingKey, stringToSign);

        var baseUri = objectUri.GetLeftPart(UriPartial.Path);
        return new Uri($"{baseUri}?{canonicalQuery}&X-Amz-Signature={signature}");
    }

    public static string EncodeUriComponent(string value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;

        var bytes = Encoding.UTF8.GetBytes(value);
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
        {
            if (IsUnreserved(b))
                sb.Append((char)b);
            else
                sb.Append('%').Append(b.ToString("X2", CultureInfo.InvariantCulture));
        }

        return sb.ToString();
    }

    private static bool IsUnreserved(byte b) =>
        (b >= 'A' && b <= 'Z')
        || (b >= 'a' && b <= 'z')
        || (b >= '0' && b <= '9')
        || b is (byte)'-' or (byte)'_' or (byte)'.' or (byte)'~';

    private static string FormatHost(Uri uri) =>
        uri.IsDefaultPort
            ? uri.Host.ToLowerInvariant()
            : $"{uri.Host.ToLowerInvariant()}:{uri.Port}";

    private static string EncodeCanonicalPath(string absolutePath)
    {
        if (string.IsNullOrEmpty(absolutePath) || absolutePath == "/")
            return "/";

        var segments = absolutePath.Split('/');
        for (var i = 0; i < segments.Length; i++)
        {
            if (segments[i].Length > 0)
                segments[i] = EncodeUriComponent(Uri.UnescapeDataString(segments[i]));
        }

        var path = string.Join('/', segments);
        return path.StartsWith('/') ? path : "/" + path;
    }

    private static string BuildCanonicalQueryString(string query)
    {
        if (string.IsNullOrEmpty(query)) return string.Empty;

        var raw = query.StartsWith('?') ? query[1..] : query;
        if (string.IsNullOrEmpty(raw)) return string.Empty;

        var pairs = raw.Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(part =>
            {
                var idx = part.IndexOf('=');
                if (idx < 0)
                    return (Key: EncodeUriComponent(Uri.UnescapeDataString(part)), Value: string.Empty);

                var key = EncodeUriComponent(Uri.UnescapeDataString(part[..idx]));
                var val = EncodeUriComponent(Uri.UnescapeDataString(part[(idx + 1)..]));
                return (Key: key, Value: val);
            })
            .OrderBy(p => p.Key, StringComparer.Ordinal)
            .ThenBy(p => p.Value, StringComparer.Ordinal)
            .Select(p => $"{p.Key}={p.Value}");

        return string.Join('&', pairs);
    }

    private static byte[] DeriveSigningKey(string secretAccessKey, string dateStamp, string region, string service)
    {
        var kSecret = Encoding.UTF8.GetBytes("AWS4" + secretAccessKey);
        var kDate = ComputeHmacSha256(kSecret, dateStamp);
        var kRegion = ComputeHmacSha256(kDate, region);
        var kService = ComputeHmacSha256(kRegion, service);
        return ComputeHmacSha256(kService, "aws4_request");
    }

    private static string ComputeSha256Hex(ReadOnlySpan<byte> data)
    {
        Span<byte> hash = stackalloc byte[SHA256.HashSizeInBytes];
        SHA256.HashData(data, hash);
        return Convert.ToHexStringLower(hash);
    }

    private static byte[] ComputeHmacSha256(byte[] key, string data)
    {
        using var hmac = new HMACSHA256(key);
        return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
    }

    private static string ComputeHmacSha256Hex(byte[] key, string data) =>
        Convert.ToHexStringLower(ComputeHmacSha256(key, data));
}
