using Meezan.Application.Common.Text;
using System.Text.RegularExpressions;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>
/// The first guess for a fund's category. The source gives its kind; for an equity fund the name may also say an index or a sector.
/// Two different signs, or a description that says something else than the name, leave it on the top category, where the admin list asks for a look.
/// A fund is never called active by a guess.
/// </summary>
public static class FundClassifier
{
    private const string Equity = "equity";

    private static readonly (string Category, string? Index, string[] Words)[] Signs =
    [
        ("equity-passive-egx30", "EGX30", ["egx30", "egx 30"]),
        ("equity-passive-egx33", "EGX33", ["egx33", "egx 33"]),
        ("equity-passive-egx35", "EGX35-LV", ["egx35", "egx 35"]),
        ("equity-passive-egx70", "EGX70", ["egx70", "egx 70"]),
        ("equity-passive-egx100", "EGX100", ["egx100", "egx 100"]),
        ("sector-financial", null, ["المالي", "البنوك", "financial", "banks", "bank"]),
        ("sector-real-estate", null, ["عقاري", "عقارات", "real estate"]),
        ("sector-consumer", null, ["استهلاكي", "consumer"]),
        ("sector-industrial", null, ["صناعي", "industrial"]),
        ("sector-technology", null, ["تكنولوجي", "تقنية", "technology", "tech"]),
        ("sector-ipo", null, ["اكتتاب", "ipo"]),
    ];

    /// <summary>Null when the source does not say what kind of fund it is.</summary>
    public static FundClass? Classify(string? kind, string currency, string nameAr, string? nameEn, string? description)
    {
        var top = kind?.Trim().ToLowerInvariant() switch
        {
            "money_market" => "money-market",
            "fixed_income" => currency switch { "EUR" => "fixed-income-eur", "USD" => "fixed-income-usd", _ => "fixed-income-egp" },
            "fixed_income_usd" => "fixed-income-usd",
            "balanced" => "balanced",
            "gold" => "gold",
            "commodities" or "silver" => "silver",
            "capital_preservation" => "capital-preservation",
            "equity" or "index" => Equity,
            _ => null,
        };
        if (top != Equity) return top is null ? null : new(top, top);

        var named = Find($"{nameAr} {nameEn}");
        var disagrees = named.Count == 1 && Find(description).Any(sign => sign != named[0]);
        return named.Count == 1 && !disagrees ? new(top, Signs[named[0]].Category, Signs[named[0]].Index) : new(top, top);
    }

    private static List<int> Find(string? text)
    {
        var normal = SearchText.Normalize(text ?? "");
        return [.. Enumerable.Range(0, Signs.Length).Where(i => Signs[i].Words.Any(word => Has(normal, SearchText.Normalize(word))))];
    }

    /// <summary>An English word must stand alone, so "tech" is not found in "techniques". Arabic words carry letters before and after.</summary>
    private static bool Has(string text, string word) => char.IsAscii(word[0]) ? Regex.IsMatch(text, $@"(?<![a-z0-9]){Regex.Escape(word)}(?![a-z0-9])") : text.Contains(word, StringComparison.Ordinal);
}
