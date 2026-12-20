using AngleSharp;
using AngleSharp.Html.Dom;
using Meezan.Application.Common.Interfaces.Integrations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

internal static partial class MubasherIndexHtmlParser
{
    public static async Task<MarketSnapshotQuote?> ParseIndexSummaryAsync(string html, CancellationToken ct)
    {
        var config = Configuration.Default;
        using var context = BrowsingContext.New(config);
        var doc = await context.OpenAsync(req => req.Content(html), ct) as IHtmlDocument;
        if (doc == null) return null;

        var valueEl = doc.QuerySelector(".market-summary__last-price");
        var changeEl = doc.QuerySelector(".market-summary__change");
        var changePctEl = doc.QuerySelector(".market-summary__change-percentage");
        var dateEl = doc.QuerySelector(".market-summary__date");
        if (valueEl == null || changePctEl == null) return null;

        var value = ParseDecimal(valueEl.TextContent);
        var changePct = ParseSignedPercent(changePctEl.TextContent);
        var change = ParseSignedDecimal(changeEl?.TextContent);
        if (value == null || changePct == null) return null;

        var cls = (changePctEl.ClassName ?? string.Empty).ToLowerInvariant();
        var isUp = cls.Contains("up") && !cls.Contains("down");
        var isDown = cls.Contains("down") && !cls.Contains("up");

        var dateText = dateEl != null ? Whitespace(dateEl.TextContent) : null;
        if (string.IsNullOrWhiteSpace(dateText)) dateText = null;

        return new MarketSnapshotQuote(value, change, changePct, isUp && !isDown, dateText);
    }

    public static decimal? ParseDecimal(string? text)
    {
        var digits = ExtractDigits(text);
        if (digits == null) return null;
        if (decimal.TryParse(digits, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var val))
            return val;
        return null;
    }

    public static decimal? ParseSignedPercent(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var t = NormalizeDigits(text.Trim());
        var negative = false;
        if (t.StartsWith('(') && t.EndsWith(')'))
        {
            negative = true;
            t = t.Substring(1, t.Length - 2);
        }
        t = t.Replace("%", string.Empty).Trim();
        t = t.Replace('−', '-').Replace('–', '-');
        var m = SignedNumberRegex().Match(t);
        if (!m.Success) return null;
        if (!decimal.TryParse(m.Value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var val))
            return null;
        return negative ? -Math.Abs(val) : val;
    }

    public static decimal? ParseSignedDecimal(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var t = NormalizeDigits(text.Trim());
        var negative = false;
        if (t.StartsWith('(') && t.EndsWith(')'))
        {
            negative = true;
            t = t.Substring(1, t.Length - 2);
        }
        t = t.Replace('−', '-').Replace('–', '-').Replace(",", string.Empty).Trim();
        if (!SignedNumberRegex().IsMatch(t)) return null;
        if (!decimal.TryParse(t, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var val))
            return null;
        return negative ? -Math.Abs(val) : val;
    }

    private static string Whitespace(string? s)
        => string.IsNullOrWhiteSpace(s) ? string.Empty : WhitespaceRegex().Replace(s.Trim(), " ");

    private static string? ExtractDigits(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var t = NormalizeDigits(text).Replace(",", string.Empty).Trim();
        var m = SignedNumberRegex().Match(t);
        return m.Success ? m.Value : null;
    }

    private static string NormalizeDigits(string text)
    {
        var chars = text.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] >= '٠' && chars[i] <= '٩') chars[i] = (char)('0' + (chars[i] - '٠'));
            else if (chars[i] >= '۰' && chars[i] <= '۹') chars[i] = (char)('0' + (chars[i] - '۰'));
        }
        return new string(chars);
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    [GeneratedRegex(@"-?[\d,]*\.?\d+")]
    private static partial Regex SignedNumberRegex();
}
