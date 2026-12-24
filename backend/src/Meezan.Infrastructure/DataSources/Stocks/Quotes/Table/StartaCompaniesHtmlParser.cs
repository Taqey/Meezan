using AngleSharp;
using AngleSharp.Html.Dom;
using System.Globalization;

namespace Meezan.Infrastructure.DataSources.Stocks.Quotes.Table;

internal static class StartaCompaniesHtmlParser
{
    public static async Task<List<StartaCompanyQuote>> ParseAsync(string html, CancellationToken ct)
    {
        var config = Configuration.Default;
        using var context = BrowsingContext.New(config);
        var doc = await context.OpenAsync(req => req.Content(html), ct) as IHtmlDocument;
        if (doc is null) return new List<StartaCompanyQuote>();

        var results = new List<StartaCompanyQuote>();
        var rows = doc.QuerySelectorAll("tbody tr");

        foreach (var row in rows)
        {
            var cols = row.QuerySelectorAll("td");
            if (cols.Length < 6) continue;

            var nameCol = cols[1];
            var nameArElem = nameCol.QuerySelector("[dir='rtl']");
            var nameAr = nameArElem?.TextContent?.Trim() ?? string.Empty;

            var fullText = nameCol.TextContent.Trim();
            var nameEn = !string.IsNullOrEmpty(nameAr)
                ? fullText.Replace(nameAr, "").Trim()
                : fullText;

            var symLink = cols[2].QuerySelector("a");
            var symbol = (symLink?.TextContent ?? cols[2].TextContent).Trim();
            var sector = cols[3].TextContent.Trim();

            var rawPrice = cols[4].TextContent.Trim();
            var (price, currency, isStalePrice) = ParsePriceAndCurrency(rawPrice);

            var rawChange = cols[5].TextContent.Trim();
            var changePct = ParseChange(rawChange);

            results.Add(new StartaCompanyQuote(
                Symbol: symbol,
                NameEn: nameEn,
                NameAr: nameAr,
                SectorName: sector,
                Price: price,
                Currency: currency,
                ChangePct: isStalePrice ? 0m : changePct,
                IsStale: isStalePrice
            ));
        }

        return results;
    }

    private static (decimal? Price, string? Currency, bool IsStale) ParsePriceAndCurrency(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.Contains("—"))
            return (null, null, true);

        var cleaned = raw.Replace("\u2066", "").Replace("\u2069", "").Replace(",", "").Trim();
        string? curr = null;

        if (cleaned.EndsWith("USD", StringComparison.OrdinalIgnoreCase))
        {
            curr = "USD";
            cleaned = cleaned.Replace("USD", "", StringComparison.OrdinalIgnoreCase).Trim();
        }
        else if (cleaned.EndsWith("EGP", StringComparison.OrdinalIgnoreCase))
        {
            curr = "EGP";
            cleaned = cleaned.Replace("EGP", "", StringComparison.OrdinalIgnoreCase).Trim();
        }

        if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
        {
            return (price, curr, false);
        }

        return (null, curr, true);
    }

    private static decimal? ParseChange(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.Contains("—"))
            return 0m;

        var cleaned = raw.Replace("\u2066", "").Replace("\u2069", "").Replace("%", "").Replace("+", "").Trim();
        if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
        {
            return val;
        }

        return 0m;
    }
}
