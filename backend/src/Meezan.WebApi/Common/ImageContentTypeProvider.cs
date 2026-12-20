using Microsoft.AspNetCore.StaticFiles;

namespace Meezan.WebApi.Common;

/// <summary>Serves ONLY real image types from /fund-logos (never HTML/SVG-executed content).</summary>
internal sealed class ImageContentTypeProvider : FileExtensionContentTypeProvider
{
    public static readonly ImageContentTypeProvider Instance = new();

    public ImageContentTypeProvider()
    {
        // Remove every mapping, then allow only the five raster formats we store.
        foreach (var ext in Mappings.Keys.ToList())
        {
            if (ext is ".png" or ".jpg" or ".jpeg" or ".webp" or ".gif") continue;
            Mappings.Remove(ext);
        }
        Mappings[".svg"] = "text/plain";
    }
}
