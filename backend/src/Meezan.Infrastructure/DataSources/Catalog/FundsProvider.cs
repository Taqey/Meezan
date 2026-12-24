namespace Meezan.Infrastructure.DataSources.Catalog;

/// <summary>
/// The public pages of the funds: one for each, with its latest price and the day of that price, and the sitemap that names them all.
/// Its robots.txt allows them and forbids /api/*, which is never asked (checked 24 December 2026).
/// </summary>
public static class FundsProvider
{
    /// <summary>Its robots.txt points to it. The page with the list shows only 100 funds and mixes in some of other countries.</summary>
    public const string ListUrl = "https://snduk.com/sitemap.xml";

    /// <summary>Who we are, said plainly.</summary>
    public const string UserAgent = "MeezanFunds/1.0";

    /// <summary>Written in the sitemap like a fund, but they are not one.</summary>
    public static readonly IReadOnlySet<string> OtherPages = new HashSet<string> { "compare", "categories" };

    public static string PageUrl(string page) => $"https://snduk.com/eg/funds/{Uri.EscapeDataString(page)}?lang=ar";
}
