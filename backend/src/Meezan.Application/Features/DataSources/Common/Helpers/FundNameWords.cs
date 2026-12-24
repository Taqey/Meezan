using Meezan.Application.Features.DataSources.Common.Models;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>The words of a fund's names that say which fund it is, without the ways people write them differently and the words every fund has.</summary>
public sealed partial class FundNameWords
{
    /// <summary>Said about many funds, so they tell nothing. Kind, currency, Shariah and numbers are read before they are dropped.</summary>
    private static readonly HashSet<string> Common = [.. """
        صندوق صناديق استثمار استثمارات موشر ذو ذات عايد تراكمي توزيع توزيعات دوري دوريه يوميه في من مع علي او ادوات اداه اسهم متداوله متوافق متوافقه احكام اوراق ماليه مصري مصريه شركه بنك مصرف اصدار جنيه دولار امريكي يورو
        fund funds the of in for and with bank mutual investment index issuance no egp usd euro eur cumulative return compliant al el sectoral sectorial equity asset management
        """.Split((char[])[' ', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)];

    private static readonly string[] ShariahWords = ["شريع", "اسلام", "shari", "islam"];
    private static readonly string[] Prefixes = ["وال", "بال", "لل", "ال"];

    private static readonly Dictionary<string, int> Ordinals = Enumerate(
        ["اول", "ثاني", "ثالث", "رابع", "خامس", "سادس", "سابع", "ثامن", "تاسع", "عاشر"], ["اولي", "ثانيه", "ثالثه", "رابعه", "خامسه", "سادسه", "سابعه", "ثامنه", "تاسعه", "عاشره"],
        ["first", "second", "third", "fourth", "fifth", "sixth", "seventh", "eighth", "ninth", "tenth"], ["1st", "2nd", "3rd", "4th", "5th", "6th", "7th", "8th", "9th", "10th"], ["", "ii", "iii", "iv"]);

    private FundNameWords(FundIdentity fund, HashSet<string> arabic, HashSet<string> english, HashSet<int> numbers, string currency, bool? isShariah, bool saysShariah) =>
        (Fund, Arabic, English, Numbers, Currency, IsShariah, SaysShariahItself) = (fund, arabic, english, numbers, currency, isShariah, saysShariah);

    public FundIdentity Fund { get; }
    public IReadOnlySet<string> Arabic { get; }
    public IReadOnlySet<string> English { get; }

    /// <summary>Issue, index and year: 1 and "الأول" are one number.</summary>
    public IReadOnlySet<int> Numbers { get; }
    public string Currency { get; }

    /// <summary>The name counts before the flag of the source, which is wrong for some funds. Null when neither says.</summary>
    public bool? IsShariah { get; }

    /// <summary>The word is in the name.</summary>
    public bool SaysShariahItself { get; }

    public static FundNameWords Read(FundIdentity fund)
    {
        var (words, numbers) = (new HashSet<string>(), new HashSet<int>());
        foreach (Match piece in Piece().Matches(Simplify($"{fund.NameAr} {fund.NameEn}")))
        {
            var word = WithoutPrefix(piece.Value);
            if (Ordinals.TryGetValue(word, out var order)) numbers.Add(order);
            else if (int.TryParse(word, NumberStyles.None, CultureInfo.InvariantCulture, out var number)) numbers.Add(number);
            else words.Add(word);
        }

        var saysShariah = words.Any(SaysShariah);
        var isShariah = saysShariah ? true : fund.IsShariah;
        var currency = fund.Currency != "EGP" ? fund.Currency : words.Overlaps(["دولار", "usd"]) ? "USD" : words.Overlaps(["يورو", "euro", "eur"]) ? "EUR" : "EGP";
        words.RemoveWhere(word => word.Length < 2 || Common.Contains(word) || SaysShariah(word));
        return new(fund, [.. words.Where(IsArabic)], [.. words.Where(word => !IsArabic(word))], numbers, currency, isShariah, saysShariah);
    }

    /// <summary>One spelling for the letters, digits and shapes that people and keyboards mix.</summary>
    private static string Simplify(string text)
    {
        var result = new StringBuilder(text.Length);
        foreach (var letter in text.Normalize(NormalizationForm.FormKC).ToLowerInvariant())
        {
            if (letter is >= '\u064B' and <= '\u065F' or '\u0670' or '\u0640') continue;
            if (char.IsDigit(letter)) result.Append((int)char.GetNumericValue(letter));
            else if (letter == '$') result.Append(" usd ");
            else result.Append(letter switch { 'أ' or 'إ' or 'آ' or 'ٱ' => 'ا', 'ى' or 'ی' or 'ئ' => 'ي', 'ة' => 'ه', 'ؤ' => 'و', _ => letter });
        }

        return result.ToString();
    }

    private static string WithoutPrefix(string word) =>
        IsArabic(word) && Array.Find(Prefixes, p => word.StartsWith(p, StringComparison.Ordinal) && word.Length - p.Length >= 3) is { } prefix ? word[prefix.Length..] : word;

    private static bool SaysShariah(string word) => ShariahWords.Any(x => word.StartsWith(x, StringComparison.Ordinal));

    private static bool IsArabic(string word) => word[0] is >= '\u0600' and <= '\u06FF';

    private static Dictionary<string, int> Enumerate(params string[][] lists) =>
        lists.SelectMany(list => list.Select((word, i) => (word, i))).Where(x => x.word != "").ToDictionary(x => x.word, x => x.i + 1);

    /// <summary>"EGX33" is a word and a number, "1st" is one piece.</summary>
    [GeneratedRegex(@"\d+(?:st|nd|rd|th)\b|\p{L}+|\d+")]
    private static partial Regex Piece();
}
