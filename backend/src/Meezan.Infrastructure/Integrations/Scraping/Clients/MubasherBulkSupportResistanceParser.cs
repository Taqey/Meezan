using AngleSharp;
using AngleSharp.Html.Dom;
using Meezan.Application.Common.Interfaces.Integrations;
using System.Globalization;
using System.Text.Json;

namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

internal static class MubasherBulkSupportResistanceParser
{
    public static async Task<List<BulkSupportResistanceRow>> ParseTableHtmlAsync(
        string html,
        CancellationToken ct = default)
    {
        var results = new List<BulkSupportResistanceRow>();
        if (string.IsNullOrWhiteSpace(html)) return results;

        var config = Configuration.Default;
        using var context = BrowsingContext.New(config);
        var doc = await context.OpenAsync(req => req.Content(html), ct) as IHtmlDocument;
        if (doc is null) return results;

        foreach (var row in doc.QuerySelectorAll("tbody tr"))
        {
            var cols = row.QuerySelectorAll("td");
            if (cols.Length < 4) continue;

            var nameAr = cols[0].TextContent.Trim();
            if (string.IsNullOrWhiteSpace(nameAr)) continue;

            var lastPrice = ParseDecimalSafe(cols[1].TextContent);
            var changePct = ParseDecimalSafe(cols[2].TextContent);

            var srSpans = cols[3].QuerySelectorAll("span.keep-ltr");
            decimal? s1 = srSpans.Length >= 1 ? ParseDecimalSafe(srSpans[0].TextContent) : null;
            decimal? r1 = srSpans.Length >= 2 ? ParseDecimalSafe(srSpans[srSpans.Length - 1].TextContent) : null;
            var updated = cols.Length >= 5 ? cols[4].TextContent.Trim() : null;

            results.Add(new BulkSupportResistanceRow(nameAr, lastPrice, changePct, s1, r1, updated));
        }

        return results;
    }

    public static (List<ScrapedSupportResistance> Items, bool IsLast) ParseApiJson(string json)
    {
        var items = new List<ScrapedSupportResistance>();
        if (string.IsNullOrWhiteSpace(json)) return (items, true);

        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
            return (items, true);

        bool isLast = data.TryGetProperty("isLast", out var il) && il.ValueKind == JsonValueKind.True;
        if (!data.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
            return (items, isLast);

        foreach (var row in content.EnumerateArray())
        {
            var url = row.TryGetProperty("url", out var u) ? u.GetString() : null;
            var ticker = url?.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault()?.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(ticker)) continue;

            decimal? last = ReadJsonDecimal(row, "lastPrice");
            decimal? chg = ReadJsonDecimal(row, "changePercentage");
            decimal? r1 = ReadJsonDecimal(row, "l1Resistance");
            decimal? r2 = ReadJsonDecimal(row, "l2Resistance");
            decimal? s1 = ReadJsonDecimal(row, "l1Support");
            decimal? s2 = ReadJsonDecimal(row, "l2Support");
            decimal? pivot = last.HasValue && r1.HasValue && s1.HasValue
                ? Math.Round((r1.Value + s1.Value + last.Value) / 3m, 4)
                : null;

            items.Add(new ScrapedSupportResistance(
                Ticker: ticker,
                LastPrice: last,
                ChangePct: chg,
                Pivot: pivot,
                R1: r1,
                R2: r2,
                S1: s1,
                S2: s2
            ));
        }

        return (items, isLast);
    }

    private static decimal? ParseDecimalSafe(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var s = raw.Replace("%", "").Replace(",", "").Replace("+", "").Trim();
        return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : null;
    }

    private static decimal? ReadJsonDecimal(JsonElement obj, string prop)
    {
        if (!obj.TryGetProperty(prop, out var el)) return null;
        if (el.ValueKind == JsonValueKind.Number && el.TryGetDecimal(out var d)) return d;
        if (el.ValueKind == JsonValueKind.String &&
            decimal.TryParse(el.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
            return parsed;
        return null;
    }
}
