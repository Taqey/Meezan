using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>
/// Finds the fund of ours that a fund of the source probably is. First what makes two issues different whatever their names say: currency, numbers, Shariah.
/// Then the names: a word counts more the fewer of our funds have it, so a shared bank name proves little and a shared "كنوز" proves a lot.
/// </summary>
public sealed class FundMatcher
{
    /// <summary>Nearly every word on both sides agrees.</summary>
    private const double Equal = 0.85;

    /// <summary>Nearly every word of the shorter name is in the longer one.</summary>
    private const double Inside = 0.75;

    /// <summary>A company name alone weighs less than this, and does not make two funds one.</summary>
    private const double EnoughWeight = 3;

    /// <summary>A name with one of these and the same name without it are two funds, such as سهمي and سهمي 70.</summary>
    private static readonly HashSet<int> IndexNumbers = [30, 33, 35, 70, 100];

    /// <summary>A word that is only nearly the same counts a little less, so the fund with the very word comes first: أمان and جمان are two funds.</summary>
    private const double NearWord = 0.9;

    private readonly List<FundNameWords> _ours;
    private readonly Dictionary<string, int> _uses;

    public FundMatcher(IEnumerable<FundIdentity> ours)
    {
        _ours = [.. ours.Select(FundNameWords.Read)];
        _uses = _ours.SelectMany(x => x.Arabic.Concat(x.English)).GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
    }

    /// <summary>A fund that is probably the same comes before a closer one that is not. Null only when we have no funds.</summary>
    public FundMatch? Closest(FundIdentity fund)
    {
        var words = FundNameWords.Read(fund);
        return _ours.Select(x => Compare(words, x)).OrderByDescending(x => x.IsSame).ThenByDescending(x => x.Closeness).FirstOrDefault();
    }

    private FundMatch Compare(FundNameWords theirs, FundNameWords ours)
    {
        var code = ours.Fund.Code;
        List<(double More, double Less, double Weight)> names = [.. new[] { Overlap(theirs.Arabic, ours.Arabic), Overlap(theirs.English, ours.English) }.OfType<(double, double, double)>()];
        if (names.Count == 0) return new(code, false, "the names have no word that tells", 0);

        var (inside, all, best) = (names.Average(x => x.More), names.Min(x => x.Less), names.Max(x => x.Less));
        var closeness = Math.Round((inside + all + best) / 3 - (theirs.SaysShariahItself == ours.SaysShariahItself ? 0 : 0.01), 4);
        if (Difference(theirs, ours) is { } difference) return new(code, false, difference, closeness);
        if (all >= Equal) return new(code, true, "the names are equal", closeness);
        if (theirs.Fund.ManagerCode is { } manager && ours.Fund.ManagerCode is { } other && !manager.Equals(other, StringComparison.OrdinalIgnoreCase)) return new(code, false, "another company and the names are not equal", closeness);
        if (theirs.Fund.Kind is { } kind && ours.Fund.Kind is { } ourKind && Family(kind) != Family(ourKind)) return new(code, false, $"another kind, {kind} and {ourKind}", closeness);
        if (best >= Equal) return new(code, true, "the names are equal in one language", closeness);
        return inside >= Inside && names.Max(x => x.Weight) >= EnoughWeight ? new(code, true, "one name is inside the other", closeness) : new(code, false, "the names have different words", closeness);
    }

    private static string? Difference(FundNameWords theirs, FundNameWords ours)
    {
        if (theirs.Currency != ours.Currency) return $"another currency, {theirs.Currency} and {ours.Currency}";
        var (onlyTheirs, onlyOurs) = (theirs.Numbers.Except(ours.Numbers).ToList(), ours.Numbers.Except(theirs.Numbers).ToList());
        if (onlyTheirs.Count > 0 && onlyOurs.Count > 0) return $"another number, {string.Join('/', onlyTheirs.Order())} and {string.Join('/', onlyOurs.Order())}";
        List<int> onlyOne = [.. onlyTheirs, .. onlyOurs];
        if (onlyOne.Count > 0 && onlyOne.All(IndexNumbers.Contains) && !theirs.Numbers.Overlaps(ours.Numbers)) return $"only {(onlyTheirs.Count > 0 ? "the new name" : "ours")} has the number {string.Join('/', onlyOne)}";
        return theirs.IsShariah is { } shariah && ours.IsShariah is { } ourShariah && shariah != ourShariah ? $"only {(shariah ? "the new one" : "ours")} is Shariah" : null;
    }

    /// <summary>The share of each name that the other one has, or null when one of them says nothing in this language.</summary>
    private (double More, double Less, double Weight)? Overlap(IReadOnlySet<string> first, IReadOnlySet<string> second)
    {
        if (first.Count == 0 || second.Count == 0) return null;
        var (one, other) = (Shared(first, second), Shared(second, first));
        var (oneShare, otherShare) = (one / first.Sum(Weight), other / second.Sum(Weight));
        return (Math.Max(oneShare, otherShare), Math.Min(oneShare, otherShare), one);
    }

    private double Shared(IReadOnlySet<string> words, IReadOnlySet<string> others) => words.Sum(word => others.Contains(word) ? Weight(word) : others.Any(x => IsLike(word, x)) ? Weight(word) * NearWord : 0);

    private double Weight(string word) => Math.Log((_ours.Count + 1d) / _uses.GetValueOrDefault(word, 1));

    /// <summary>Money market and fixed income are one: the source moves the same fund between the two. Active, passive and sector funds all hold shares.</summary>
    private static string Family(string kind) =>
        kind is "money-market" or "cash-and-income" or "sukuk" || kind.StartsWith("fixed-income", StringComparison.Ordinal) ? "income"
        : kind.StartsWith("equity", StringComparison.Ordinal) || kind.StartsWith("sector-", StringComparison.Ordinal) ? "equity" : kind;

    /// <summary>One letter off, or two in a long word: names are typed by hand and written in English in many ways.</summary>
    private static bool IsLike(string first, string second)
    {
        if (first == second) return true;
        var shorter = Math.Min(first.Length, second.Length);
        var allowed = shorter >= 8 ? 2 : 1;
        return shorter >= 4 && Math.Abs(first.Length - second.Length) <= allowed && Distance(first, second) <= allowed;
    }

    private static int Distance(string first, string second)
    {
        var row = Enumerable.Range(0, second.Length + 1).ToArray();
        for (var i = 1; i <= first.Length; i++)
        {
            var corner = row[0];
            row[0] = i;
            for (var j = 1; j <= second.Length; j++) (corner, row[j]) = (row[j], Math.Min(Math.Min(row[j], row[j - 1]) + 1, corner + (first[i - 1] == second[j - 1] ? 0 : 1)));
        }

        return row[^1];
    }
}
