using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Services.Gold;
using Meezan.Infrastructure.DataSources.Catalog;
using System.Globalization;

namespace Meezan.Infrastructure.DataSources.Gold;

/// <summary>Reads the table of the page. Anything missing or unreadable gives null: half a table is never used.</summary>
public static class GoldPageParser
{
    private const string Pound = "pound";

    public static SourceGold? Read(string html)
    {
        using var page = new HtmlParser().ParseDocument(html);
        var written = page.QuerySelector("time[data-testid=prices-updated]")?.GetAttribute("datetime");
        if (!DateTimeOffset.TryParse(written, CultureInfo.InvariantCulture, DateTimeStyles.None, out var at)) return null;

        var rows = new Dictionary<string, GoldPageRow>();
        foreach (var row in page.QuerySelectorAll("tr[data-testid=prices-row]"))
        {
            if (row.GetAttribute("data-unit") is { } unit && Unit(unit, row) is { } key && ReadRow(row) is { } numbers) rows.TryAdd(key, numbers);
        }

        var others = GoldPrices.Karats.Where(k => k != GoldPrices.Base).Select(k => (Karat: k, Row: rows.GetValueOrDefault(Text(k)))).ToList();
        if (!rows.TryGetValue(Text(GoldPrices.Base), out var main) || !rows.TryGetValue(Pound, out var pound) || others.Exists(x => x.Row is null)) return null;
        return new(main.Sell, main.Buy, main.AboveWorld, pound.Sell, pound.Buy, Whole(at.UtcDateTime), GoldProvider.Name, [.. others.Select(x => new SourceGoldKarat(x.Karat, x.Row!.Sell, x.Row.Buy))]);
    }

    /// <summary>The pound's row is known by its words, whatever the page calls its unit.</summary>
    private static string? Unit(string unit, IElement row) =>
        int.TryParse(unit, NumberStyles.None, CultureInfo.InvariantCulture, out _) ? unit : row.TextContent.Contains("جنيه ذهب", StringComparison.Ordinal) ? Pound : null;

    /// <summary>Four numbers in this order: sell, how far it is from the world price, buy, and the same for buy.</summary>
    private static GoldPageRow? ReadRow(IElement row)
    {
        var numbers = row.QuerySelectorAll("[data-testid=price-figure]").Select(x => Number(x.TextContent)).ToList();
        if (numbers is not [{ } sell, { } gap, { } buy, ..]) return null;
        return row.QuerySelector("[data-gap]")?.GetAttribute("data-gap") switch
        {
            "positive" => new(sell, buy, Math.Abs(gap)),
            "negative" => new(sell, buy, -Math.Abs(gap)),
            _ => gap == 0 ? new(sell, buy, 0) : null
        };
    }

    private static decimal? Number(string text) => decimal.TryParse(text.Trim(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static string Text(int karat) => karat.ToString(CultureInfo.InvariantCulture);

    private static DateTime Whole(DateTime utc) => utc.AddTicks(-(utc.Ticks % TimeSpan.TicksPerSecond));
}
