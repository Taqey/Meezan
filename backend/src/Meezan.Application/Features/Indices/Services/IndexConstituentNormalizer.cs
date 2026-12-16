namespace Meezan.Application.Features.Indices.Services;

public static class IndexConstituentNormalizer
{
    public static string ComputeTicker(string? reutersCode, string symbolCode)
    {
        if (!string.IsNullOrWhiteSpace(reutersCode))
        {
            var trimmed = reutersCode.Trim().TrimEnd('.');
            var dotIndex = trimmed.IndexOf('.');
            if (dotIndex > 0)
            {
                var prefix = trimmed[..dotIndex].Trim();
                if (!string.IsNullOrWhiteSpace(prefix))
                {
                    return prefix.ToUpperInvariant();
                }
            }
            else if (!string.IsNullOrWhiteSpace(trimmed))
            {
                return trimmed.ToUpperInvariant();
            }
        }

        return (symbolCode ?? string.Empty).Trim().ToUpperInvariant();
    }

    public static bool IsShariahIndex(string indexCode)
        => string.Equals(indexCode, "Shariah", StringComparison.OrdinalIgnoreCase)
        || string.Equals(indexCode, "EGX33", StringComparison.OrdinalIgnoreCase)
        || string.Equals(indexCode, "EGX 33", StringComparison.OrdinalIgnoreCase);
}
