using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;
using System.Text.RegularExpressions;

namespace Meezan.UnitTests.Application;

/// <summary>The same fund with a small difference in its name is never called new, and no two of ours are called one (owner, 2026-12-24).</summary>
public sealed partial class FundMatcherTests
{
    private static readonly FundMatcher Matcher = new(OurFunds.All);

    [Fact]
    public void No_two_of_our_funds_are_the_same()
    {
        Assert.Equal(187, OurFunds.All.Count);
        Assert.Empty(OurFunds.All.Select(fund => (fund.Code, Match: new FundMatcher(OurFunds.All.Where(x => x != fund)).Closest(fund)!)).Where(x => x.Match.IsSame));
    }

    public static TheoryData<string> Spellings => [.. Changes.Keys];

    [Theory]
    [MemberData(nameof(Spellings))]
    public void Each_of_ours_is_recognised_when_written_differently(string change)
    {
        var wrong = OurFunds.All.Select(fund => (fund.Code, Match: Matcher.Closest(Changes[change](fund) with { Code = "OTHER" })!)).Where(x => !x.Match.IsSame || x.Match.Code != x.Code);

        Assert.Empty(wrong);
    }

    private static readonly Dictionary<string, Func<FundIdentity, FundIdentity>> Changes = new()
    {
        ["letters"] = f => f with { NameAr = f.NameAr.Replace('أ', 'ا').Replace('إ', 'ا').Replace('آ', 'ا').Replace('ة', 'ه').Replace('ى', 'ي'), NameEn = f.NameEn?.ToUpperInvariant() },
        ["tatweel, accents and Arabic digits"] = f => f with { NameAr = string.Concat(f.NameAr.Replace("صندوق", "صُنـدوق").Select(c => char.IsAsciiDigit(c) ? (char)('٠' + c - '0') : c)) },
        ["without the word fund"] = f => f with { NameAr = f.NameAr.Replace("صندوق", "").Replace("استثمار", ""), NameEn = f.NameEn?.Replace("Fund", "", StringComparison.OrdinalIgnoreCase) },
        ["with a cumulative return"] = f => f with { NameAr = f.NameAr + " ذو العائد التراكمي", NameEn = f.NameEn + " (Cumulative Return)" },
        ["other marks and spaces"] = f => f with { NameAr = Marks().Replace(f.NameAr, "  "), NameEn = Marks().Replace(f.NameEn ?? "", " – ") },
        ["another order"] = f => f with { NameAr = string.Join(' ', f.NameAr.Split(' ').Reverse()), NameEn = string.Join(' ', (f.NameEn ?? "").Split(' ').Reverse()) },
        ["a letter is missing"] = f => f with { NameAr = WithoutOneLetter(f.NameAr) },
        ["no English name"] = f => f with { NameEn = null },
        ["another English name"] = f => f with { NameEn = "Investment Fund" },
        ["English in both"] = f => f with { NameAr = f.NameEn ?? f.NameAr },
        ["another company"] = f => f with { ManagerCode = "OTHER" },
        ["no company, kind or Shariah flag"] = f => f with { ManagerCode = null, Kind = null, IsShariah = null },
    };

    /// <summary>Cut at the first dash or bracket. Two lose the index number that is part of their name, so they are told as new next to the right fund.</summary>
    [Fact]
    public void The_first_part_of_the_name_is_enough()
    {
        var unknown = OurFunds.All.Where(f => Matcher.Closest(f with { Code = "OTHER", NameAr = FirstPart(f.NameAr), NameEn = FirstPart(f.NameEn ?? "") }) is not { IsSame: true } match || match.Code != f.Code);

        Assert.Equal(["BMM", "CSF"], unknown.Select(x => x.Code).Order());
    }

    [Theory]
    [InlineData("صندوق كنز EGX100", "Kenz EGX100 Fund", "EGP", "AAIM", false, "equity")]
    [InlineData("صندوق بلتون بي 100 ( B100 )", "Beltone B100 Fund", "EGP", "BELTONE", false, "equity")]
    [InlineData("صندوق ازيموت استحقاق 2027 بالدولار", "Azimut Istihqaq 2027 USD - Az-27 Fund", "USD", "AZIMUT_EG", false, "fixed-income-usd")]
    [InlineData("صندوق استثمار بنك مصر الخامس", "Banque Misr Fifth Fund", "EGP", "CIAM", false, "equity")]
    [InlineData("صندوق جرانيت لأدوات الدخل الثابت باليورو", "Granite Fixed Income Fund EUR", "EUR", "GRANITE", false, "fixed-income-eur")]
    [InlineData("صندوق وفرة بلس المتوافق مع الشريعة", "Waffrah Plus Shariah Fund", "EGP", "ASPIRE", true, "equity")]
    [InlineData("صندوق ثاندر T30", "Thndr T30 Fund", "EGP", "THNDR", false, "equity")]
    [InlineData("صندوق زالدي للذهب", "Zaldi Gold Fund", "EGP", "ZALDI", false, "gold")]
    [InlineData("صندوق سي اي للرعاية الصحية", "CI Healthcare Sectoral Fund", "EGP", "CIAM", false, "equity")]
    [InlineData("صندوق النخبة العقاري", "Elite Real Estate Fund", "EGP", "ELITE", false, "equity")]
    public void Another_issue_index_year_currency_or_kind_is_a_new_fund(string nameAr, string nameEn, string currency, string manager, bool isShariah, string kind)
    {
        var match = Matcher.Closest(new("NEW", nameAr, nameEn, currency, manager, isShariah, kind))!;

        Assert.False(match.IsSame, $"{match.Code}: {match.Reason}");
    }

    [Theory]
    [InlineData("B35", "B70", "another number")]
    [InlineData("K35", "K70", "another number")]
    [InlineData("KSF", "K35", "another number")]
    [InlineData("ATE", "AFE", "another number")]
    [InlineData("NSE", "NSF", "has the number 70")]
    [InlineData("GRA", "GUS", "another currency")]
    [InlineData("OZU", "OZE", "another currency")]
    [InlineData("HEF", "HSE", "is Shariah")]
    [InlineData("ASO", "AZO", "is Shariah")]
    [InlineData("HEF", "HMM", "another kind")]
    [InlineData("KEB", "EBK", "another company")]
    [InlineData("N15", "SMM", "different words")]
    public void The_closest_pairs_are_told_apart_by(string one, string other, string reason) =>
        Assert.Contains(reason, new FundMatcher([.. OurFunds.All.Where(x => x.Code == other)]).Closest(OurFunds.Get(one))!.Reason);

    private static string FirstPart(string name) => End().Split(name)[0].Trim();

    private static string WithoutOneLetter(string name)
    {
        var words = name.Split(' ');
        var longest = Array.IndexOf(words, words.MaxBy(x => x.Length));
        words[longest] = words[longest].Remove(words[longest].Length / 2, 1);
        return string.Join(' ', words);
    }

    [GeneratedRegex(@"[-–—|()/]+")]
    private static partial Regex Marks();

    [GeneratedRegex(@"\s[-–—|]\s|\(")]
    private static partial Regex End();
}
