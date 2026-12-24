using System.Globalization;
using System.Text.RegularExpressions;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>The source writes the minimum by hand in several ways ("10,000 ج.م", "5 وثائق"). This makes one form in each language.</summary>
public static partial class MinimumInvestment
{
    private const string OneUnit = "وثيقة واحدة";

    public static (string? Arabic, string? English) Read(string? text, string currency)
    {
        if (string.IsNullOrWhiteSpace(text)) return (null, null);
        if (text.Contains(OneUnit)) return (OneUnit, "1 unit");
        if (text.Contains("بدون حد")) return ("من غير حد أدنى", "No minimum");
        if (FirstNumber().Match(text) is not { Success: true } match) return (text, null);

        var count = long.Parse(match.Value.Replace(",", ""), CultureInfo.InvariantCulture);
        var number = count.ToString("N0", CultureInfo.InvariantCulture);
        if (text.Contains("وثي") || text.Contains("وثا")) return ($"{number} {(count is >= 3 and <= 10 ? "وثائق" : "وثيقة")}", $"{number} units");
        var arabicCurrency = currency switch { "USD" => "دولار", "EUR" => "يورو", _ => "جنيه" };
        return ($"{number} {arabicCurrency}", $"{number} {currency}");
    }

    [GeneratedRegex(@"\d[\d,]*")]
    private static partial Regex FirstNumber();
}
