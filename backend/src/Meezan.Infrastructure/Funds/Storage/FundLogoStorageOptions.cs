namespace Meezan.Infrastructure.Funds.Storage;

public sealed class FundLogoStorageOptions
{
    /// <summary>Absolute or relative folder that production can serve. Empty = disabled.</summary>
    public string RootPath { get; set; } = string.Empty;

    /// <summary>URL prefix used to build the public URL for a stored file.</summary>
    public string PublicBaseUrl { get; set; } = string.Empty;

    public int MaxBytes { get; set; } = 2 * 1024 * 1024;

    /// <summary>Only these content types are written to disk.</summary>
    public string[] AllowedContentTypes { get; set; } =
        new[] { "image/png", "image/jpeg", "image/webp", "image/gif", "image/svg+xml" };

    /// <summary>Extensions allowed on the SOURCE url, before any content-type check.</summary>
    public string[] AllowedSourceExtensions { get; set; } =
        new[] { ".png", ".jpg", ".jpeg", ".webp", ".gif", ".svg" };
}
