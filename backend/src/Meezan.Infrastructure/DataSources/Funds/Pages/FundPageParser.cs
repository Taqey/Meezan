using Meezan.Infrastructure.DataSources.Catalog;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Meezan.Infrastructure.DataSources.Funds.Pages;

/// <summary>Reads the data that is written inside the HTML of the public pages. No script of the page is run.</summary>
public static partial class FundPageParser
{
    private const string Start = "{\"fund\":{\"id\":";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new LooseTextConverter() } };

    /// <summary>Null when the page is not a fund's, or no longer has the shape we know.</summary>
    public static FundPageFund? ReadFund(string html)
    {
        var text = JoinPieces(html);
        var start = text.IndexOf(Start, StringComparison.Ordinal);
        if (start < 0) return null;
        var bytes = Encoding.UTF8.GetBytes(text[start..]);
        try
        {
            var reader = new Utf8JsonReader(bytes);
            if (JsonSerializer.Deserialize<FundPageData>(ref reader, Json)?.Fund is not { Id: > 0, Code.Length: > 0, Name.Length: > 0 } fund) return null;
            (fund.Description, fund.DescriptionEn) = (Follow(fund.Description, text), Follow(fund.DescriptionEn, text));
            return fund;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>The last part of the address of every Egyptian fund in the sitemap. Each is there twice, once for each language.</summary>
    public static IReadOnlyList<string> ReadList(string sitemap) =>
        [.. Link().Matches(sitemap).Select(x => Uri.UnescapeDataString(x.Groups[1].Value)).Where(x => !FundsProvider.OtherPages.Contains(x)).Distinct()];

    /// <summary>The page is sent in pieces, each a JSON string.</summary>
    private static string JoinPieces(string html)
    {
        var text = new StringBuilder();
        foreach (Match piece in Piece().Matches(html))
        {
            try
            {
                text.Append(JsonSerializer.Deserialize<string>(piece.Groups[1].Value));
            }
            catch (JsonException)
            {
                // A piece that is not text holds nothing about the fund.
            }
        }

        return text.ToString();
    }

    /// <summary>A long text is written elsewhere on the page as "4b:T1a2,..." with its length in bytes, and the fund only says "$4b".</summary>
    private static string? Follow(string? value, string text)
    {
        if (value is null || Reference().Match(value) is not { Success: true } reference) return value;
        var mark = Regex.Match(text, $@"(?:^|\n|[^0-9a-f]){reference.Groups[1].Value}:T([0-9a-f]+),");
        if (!mark.Success) return null;
        var bytes = Encoding.UTF8.GetBytes(text[(mark.Index + mark.Length)..]);
        return Encoding.UTF8.GetString(bytes, 0, Math.Min(bytes.Length, int.Parse(mark.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture)));
    }

    [GeneratedRegex(@"self\.__next_f\.push\(\[1,(""(?:[^""\\]|\\.)*"")\]\)")]
    private static partial Regex Piece();

    [GeneratedRegex(@"^\$([0-9a-f]+)$")]
    private static partial Regex Reference();

    [GeneratedRegex(@"/eg/funds/([^""?/<\s]+)")]
    private static partial Regex Link();
}
