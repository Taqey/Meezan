using AngleSharp;
using AngleSharp.Html.Dom;
using Meezan.Application.Common.Interfaces.Integrations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

internal static class MubasherSupportResistanceParser
{
    private static readonly Regex SrLastPriceRegex = new(@"\n?\s*([\d,]+[.,]?\d*)\s*\n", RegexOptions.Compiled);
    private static readonly Regex SrPctToPivotRegex = new(@"Price to pivot point\s*\n?\s*(-?[\d,]+[.,]?\d*)\s*%", RegexOptions.Compiled);
    private static readonly Regex SrR2Regex = new(@"Second resistance level\s*\(r2\)\s*(-?[\d,]+[.,]?\d*)", RegexOptions.Compiled);
    private static readonly Regex SrR1Regex = new(@"First resistance level\s*\(r1\)\s*(-?[\d,]+[.,]?\d*)", RegexOptions.Compiled);
    private static readonly Regex SrPivotRegex = new(@"Pivot point\s*(-?[\d,]+[.,]?\d*)", RegexOptions.Compiled);
    private static readonly Regex SrSupportRegex = new(@"(?:First|Second) support level\s*\(d1\)\s*(-?[\d,]+[.,]?\d*)", RegexOptions.Compiled);
    private static readonly Regex SrHeaderChangeRegex = new(@"\n(-?[\d,]+[.,]?\d*)\n(-?[\d,]+[.,]?\d*)\s*%", RegexOptions.Compiled);

    public static async Task<(ScrapedSupportResistance? Data, string? Error)> ParseAsync(
        string ticker, string html, CancellationToken ct)
    {
        var config = Configuration.Default;
        using var context = BrowsingContext.New(config);
        var doc = await context.OpenAsync(req => req.Content(html), ct) as IHtmlDocument;
        if (doc is null) return (null, "Failed to parse HTML document");

        var lines = MubasherMarketHtmlParser.ExtractTextLines(doc);
        var text = string.Join("\n", lines);

        if (!text.Contains("Support and resistance"))
        {
            return (null, "Section 'Support and resistance' not found in page");
        }

        int lastIndex = text.LastIndexOf("Support and resistance", StringComparison.Ordinal);
        var srText = text[(lastIndex + "Support and resistance".Length)..];

        var lastPriceRaw = FindNum(SrLastPriceRegex, srText);
        var pctToPivotRaw = FindNum(SrPctToPivotRegex, srText);
        var r2Raw = FindNum(SrR2Regex, srText);
        var r1Raw = FindNum(SrR1Regex, srText);
        var pivotRaw = FindNum(SrPivotRegex, srText);

        var sMatches = SrSupportRegex.Matches(srText);
        string? s1Raw = sMatches.Count > 0 ? sMatches[0].Groups[1].Value : null;
        string? s2Raw = sMatches.Count > 1 ? sMatches[1].Groups[1].Value : null;

        int firstIndex = text.IndexOf("Support and resistance", StringComparison.Ordinal);
        var headerText = text[..firstIndex];

        var changeMatch = SrHeaderChangeRegex.Match(headerText);
        string? changePctRaw = changeMatch.Success ? changeMatch.Groups[2].Value : pctToPivotRaw;

        var lastPrice = CleanNumber(lastPriceRaw);
        var r2 = CleanNumber(r2Raw);
        var r1 = CleanNumber(r1Raw);
        var pivot = CleanNumber(pivotRaw);
        var s1 = CleanNumber(s1Raw);
        var s2 = CleanNumber(s2Raw);
        var changePct = CleanNumber(changePctRaw);

        var missing = new List<string>();
        if (!lastPrice.HasValue) missing.Add("last_price");
        if (!r2.HasValue) missing.Add("r2");
        if (!r1.HasValue) missing.Add("r1");
        if (!pivot.HasValue) missing.Add("pivot");
        if (!s1.HasValue) missing.Add("s1");
        if (!s2.HasValue) missing.Add("s2");

        if (missing.Count > 0)
        {
            return (null, $"Missing or unconvertible values: {string.Join(", ", missing)}");
        }

        return (new ScrapedSupportResistance(
            Ticker: ticker,
            LastPrice: lastPrice,
            ChangePct: changePct,
            Pivot: pivot,
            R1: r1,
            R2: r2,
            S1: s1,
            S2: s2), null);
    }

    private static string? FindNum(Regex pattern, string text)
    {
        var match = pattern.Match(text);
        return match.Success ? match.Groups[1].Value : null;
    }

    private static decimal? CleanNumber(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;

        var s = Regex.Replace(raw.Trim(), @"[^\d.,\-]", "").Replace(",", "");
        if (string.IsNullOrWhiteSpace(s)) return null;

        return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : null;
    }
}
