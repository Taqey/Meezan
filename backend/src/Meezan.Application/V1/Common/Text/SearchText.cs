using System.Globalization;
using System.Text;

namespace Meezan.Application.V1.Common.Text;

/// <summary>Search ignores the letters people write in more than one way.</summary>
public static class SearchText
{
    public static string Normalize(string text)
    {
        var result = new StringBuilder(text.Length);
        foreach (var letter in text.Trim().ToLowerInvariant())
        {
            if (letter is >= '\u064B' and <= '\u0652') continue;
            result.Append(letter switch { 'أ' or 'إ' or 'آ' => 'ا', 'ة' => 'ه', 'ى' => 'ي', _ => letter });
        }

        return result.ToString();
    }

    /// <summary>Names in the order a reader of the request's language expects.</summary>
    public static StringComparer NameOrder => StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true);
}
