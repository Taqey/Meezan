namespace Meezan.Infrastructure.Funds.Classification;

internal static class FundLegacySlugClassifier
{
    public static bool IsIndexCategorySlug(string slug)
        => string.Equals(slug, "index-egx30", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "index-egx33", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "index-egx70", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "index-egx100", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "tracks-egx35", StringComparison.OrdinalIgnoreCase);

    public static string NormalizeCommoditySlug(string slug)
        => string.Equals(slug, FundClassificationService.CommoditiesSlug, StringComparison.OrdinalIgnoreCase)
            ? FundClassificationService.SilverSlug
            : slug;
}
