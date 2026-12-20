using AngleSharp;
using AngleSharp.Html.Dom;
using Meezan.Application.Common.Interfaces.Integrations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

internal static class MubasherMarketHtmlParser
{
    private const string LastUpdateLabel = "آخر تحديث";

    private static readonly Dictionary<string, string> MarketFields = new()
    {
        { "القيمة الاسمية", "nominal_value" },
        { "القيمة السوقية", "market_value" },
        { "القيمة الدفترية", "book_value" },
        { "مضاعف القيمة الدفترية", "pb_ratio" },
        { "ربحية السهم", "eps" },
        { "مضاعف الربحية", "pe_ratio" },
        { "عملة التداول", "currency" },
        { "أعلى", "high" },
        { "أدنى", "low" },
        { "فتح", "open" },
        { "إغلاق سابق", "previous_close" },
        { "عدد أسهم الشركة الحالي", "shares_outstanding" }
    };

    private static readonly Regex PriceRegex = new(@"^[-+]?[\d,]*\.?\d+$", RegexOptions.Compiled);
    private static readonly Regex NumberRegex = new(@"[-+]?[\d,]*\.?\d+", RegexOptions.Compiled);

    public static async Task<ScrapedMarketData?> ParseAsync(string ticker, string html, CancellationToken ct)
    {
        var config = Configuration.Default;
        using var context = BrowsingContext.New(config);
        var doc = await context.OpenAsync(req => req.Content(html), ct) as IHtmlDocument;
        if (doc is null) return null;

        var segments = ExtractTextLines(doc);
        var fieldValues = new Dictionary<string, decimal?>();
        string? currency = null;

        for (int i = 0; i < segments.Count; i++)
        {
            var seg = segments[i].Trim();
            foreach (var (label, key) in MarketFields)
            {
                if (seg == label && i + 1 < segments.Count)
                {
                    var rawValue = segments[i + 1].Trim();
                    if (key == "currency")
                    {
                        currency = rawValue;
                    }
                    else
                    {
                        var (num, _) = SplitValue(rawValue);
                        fieldValues[key] = num;
                    }
                }
            }
        }

        var (closingPrice, lastUpdateText) = ExtractPriceAndUpdate(segments);
        var previousClose = fieldValues.GetValueOrDefault("previous_close");
        if ((closingPrice is null || closingPrice == 0m) && previousClose is > 0m)
        {
            closingPrice = previousClose;
        }

        return new ScrapedMarketData(
            Ticker: ticker,
            NominalValue: fieldValues.GetValueOrDefault("nominal_value"),
            MarketValue: fieldValues.GetValueOrDefault("market_value"),
            BookValue: fieldValues.GetValueOrDefault("book_value"),
            PbRatio: fieldValues.GetValueOrDefault("pb_ratio"),
            Eps: fieldValues.GetValueOrDefault("eps"),
            PeRatio: fieldValues.GetValueOrDefault("pe_ratio"),
            SharesOutstanding: fieldValues.GetValueOrDefault("shares_outstanding"),
            Currency: currency,
            High: fieldValues.GetValueOrDefault("high"),
            Low: fieldValues.GetValueOrDefault("low"),
            Open: fieldValues.GetValueOrDefault("open"),
            ClosingPrice: closingPrice,
            SourceLastUpdateText: lastUpdateText);
    }

    internal static List<string> ExtractTextLines(IHtmlDocument doc)
    {
        var lines = new List<string>();
        if (doc.Body is null) return lines;
        WalkTextNodes(doc.Body, lines);
        return lines;
    }

    private static void WalkTextNodes(AngleSharp.Dom.INode node, List<string> output)
    {
        if (node is AngleSharp.Html.Dom.IHtmlScriptElement or AngleSharp.Html.Dom.IHtmlStyleElement)
            return;

        if (node.NodeType == AngleSharp.Dom.NodeType.Text)
        {
            var text = node.TextContent?.Trim();
            if (!string.IsNullOrEmpty(text)) output.Add(text);
            return;
        }

        foreach (var child in node.ChildNodes)
        {
            WalkTextNodes(child, output);
        }
    }

    private static (decimal? Number, string Extra) SplitValue(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return (null, string.Empty);

        var match = NumberRegex.Match(raw);
        if (!match.Success) return (null, raw.Trim());

        var numStr = match.Value.Replace(",", "");
        decimal? number = decimal.TryParse(numStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : null;

        var extra = (raw[..match.Index] + raw[(match.Index + match.Length)..]).Trim();
        return (number, extra);
    }

    private static (decimal? Price, string? LastUpdateText) ExtractPriceAndUpdate(List<string> segments)
    {
        for (int i = 0; i < segments.Count; i++)
        {
            var seg = segments[i].Trim();
            if (seg.StartsWith(LastUpdateLabel))
            {
                var lastUpdateText = seg;
                int maxLookahead = Math.Min(i + 4, segments.Count);
                for (int j = i + 1; j < maxLookahead; j++)
                {
                    var candidateClean = segments[j].Trim().Replace(",", "");
                    if (PriceRegex.IsMatch(candidateClean) &&
                        decimal.TryParse(candidateClean, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
                    {
                        return (price, lastUpdateText);
                    }
                }
                return (null, lastUpdateText);
            }
        }

        return (null, null);
    }
}
