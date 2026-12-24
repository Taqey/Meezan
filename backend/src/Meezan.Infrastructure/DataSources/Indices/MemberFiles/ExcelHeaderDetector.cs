using System.Globalization;
using System.Text.RegularExpressions;

namespace Meezan.Infrastructure.DataSources.Indices.MemberFiles;

public static class ExcelHeaderDetector
{
    public static bool HasConstituentHeaders(Dictionary<string, int> map)
    {
        return map.Keys.Any(k =>
            k.Contains("SYMBOL", StringComparison.OrdinalIgnoreCase) ||
            k.Contains("الترقيم الدول", StringComparison.OrdinalIgnoreCase) ||
            k.Contains("اسم الشركة", StringComparison.OrdinalIgnoreCase) ||
            k.Contains("REUTERS", StringComparison.OrdinalIgnoreCase));
    }

    public static int FindColumn(Dictionary<string, int> map, params string[] candidates)
    {
        foreach (var candidate in candidates)
        {
            foreach (var kvp in map)
            {
                if (string.Equals(kvp.Key, candidate, StringComparison.OrdinalIgnoreCase) ||
                    kvp.Key.Contains(candidate, StringComparison.OrdinalIgnoreCase))
                {
                    return kvp.Value;
                }
            }
        }
        return -1;
    }

    public static int FindWeightColumn(Dictionary<string, int> map, out DateTime? effectiveDate)
    {
        effectiveDate = null;
        foreach (var kvp in map)
        {
            var key = kvp.Key;
            if (key.Contains("weight", StringComparison.OrdinalIgnoreCase) ||
                key.Contains("وزن", StringComparison.OrdinalIgnoreCase))
            {
                var match = Regex.Match(key, @"\d{1,2}[/-]\d{1,2}[/-]\d{2,4}");
                if (match.Success && DateTime.TryParse(match.Value, new CultureInfo("en-GB"), out var parsedDate))
                {
                    effectiveDate = parsedDate;
                }
                return kvp.Value;
            }
        }
        return -1;
    }
}
