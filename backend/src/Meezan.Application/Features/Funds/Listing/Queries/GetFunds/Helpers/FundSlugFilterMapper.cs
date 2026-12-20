namespace Meezan.Application.Features.Funds.Listing.Queries.GetFunds.Helpers;

public static class FundSlugFilterMapper
{
    public static string? MapLegacyFilterSlug(string slug)
    {
        var s = slug.Trim().ToLowerInvariant();
        return s switch
        {
            "commodities" => "silver",
            "index" => "index",
            "actively-managed" => "active",
            "unknown" => null,
            "index-egx30" or "index-egx33" or "index-egx70" or "index-egx100" or "tracks-egx35" => s,
            _ => s
        };
    }
}
