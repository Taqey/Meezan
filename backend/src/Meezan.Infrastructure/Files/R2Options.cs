namespace Meezan.Infrastructure.Files;

/// <summary>Cloudflare R2 (S3-compatible) configuration bound from the <c>R2</c> section (<c>R2__*</c> env vars).</summary>
public sealed class R2Options
{
    public const string SectionName = "R2";

    public string AccountId { get; set; } = string.Empty;
    public string Jurisdiction { get; set; } = string.Empty;
    public string Bucket { get; set; } = string.Empty;
    public string AccessKeyId { get; set; } = string.Empty;
    public string SecretAccessKey { get; set; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(AccountId)
        && !string.IsNullOrWhiteSpace(Bucket)
        && !string.IsNullOrWhiteSpace(AccessKeyId)
        && !string.IsNullOrWhiteSpace(SecretAccessKey);

    public string EndpointHost
    {
        get
        {
            var account = AccountId.Trim();
            var jurisdiction = Jurisdiction.Trim().ToLowerInvariant();
            return string.IsNullOrEmpty(jurisdiction)
                ? $"{account}.r2.cloudflarestorage.com"
                : $"{account}.{jurisdiction}.r2.cloudflarestorage.com";
        }
    }

    public Uri EndpointUri => new($"https://{EndpointHost}");

    public Uri BuildObjectUri(string objectKey)
    {
        var bucket = Uri.EscapeDataString(Bucket.Trim());
        var encodedKey = string.Join(
            '/',
            objectKey
                .TrimStart('/')
                .Split('/', StringSplitOptions.RemoveEmptyEntries)
                .Select(AwsSigV4Signer.EncodeUriComponent));

        return new Uri($"https://{EndpointHost}/{bucket}/{encodedKey}");
    }
}
