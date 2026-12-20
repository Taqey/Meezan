using Meezan.Domain.Entities;
using System.Text.Json;

namespace Meezan.Domain.Services;

public static class FundTextNormalizer
{
    public static string NormalizeAr(string? s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        s = s.ToLowerInvariant();
        s = s.Replace('أ', 'ا').Replace('إ', 'ا').Replace('آ', 'ا')
             .Replace('ة', 'ه').Replace('ى', 'ي').Replace('ؤ', 'و').Replace('ئ', 'ي');
        return s;
    }

    public static bool KeywordHit(string normalizedText, string keyword)
    {
        var k = NormalizeAr(keyword.Trim());
        if (string.IsNullOrEmpty(k)) return false;
        bool isLatin = k.All(c => (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == ' ' || c == '-' || c == '_');
        if (isLatin && k.Replace(" ", "").Length <= 4 && !k.Contains(' '))
        {
            int idx = 0;
            while ((idx = normalizedText.IndexOf(k, idx, StringComparison.Ordinal)) >= 0)
            {
                bool leftOk = idx == 0 || !char.IsLetterOrDigit(normalizedText[idx - 1]);
                int end = idx + k.Length;
                bool rightOk = end >= normalizedText.Length || !char.IsLetterOrDigit(normalizedText[end]);
                if (leftOk && rightOk) return true;
                idx++;
            }
            return false;
        }
        return normalizedText.Contains(k);
    }

    public static RuleShape? ParseRule(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            return JsonSerializer.Deserialize<RuleShape>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException) { return null; }
    }

    public static string FundSearchText(Fund fund)
    {
        return NormalizeAr($"{fund.NameAr} {fund.NameEn} {fund.DescriptionAr} {fund.DescriptionEn} {fund.InvestmentStrategy} {fund.TypeNameAr} {fund.TypeNameEn}");
    }
}
