using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Funds;
using System.Globalization;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>Which funds of the source are not ours. Each one is told once, until its code or its number changes.</summary>
public static class FoundFundsCheck
{
    private const string Egypt = "EG";

    /// <param name="source">Those whose pages are not known yet.</param>
    public static FoundFundsReport Run(IReadOnlyList<SourceFund> source, IReadOnlyList<FundIdentity> ours, IReadOnlyList<FoundFund> remembered)
    {
        var codes = ours.Select(x => x.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var byKey = remembered.ToDictionary(x => x.Key);
        var byCode = remembered.Where(x => x.State != FoundFundState.Ours).GroupBy(x => x.Code, StringComparer.OrdinalIgnoreCase).ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        var matcher = new FundMatcher(ours);
        var (remember, reported, notes, waiting) = (new List<FoundFund>(), new List<string>(), new List<string>(), remembered.Count(x => x.State == FoundFundState.Reported && !codes.Contains(x.Code)));
        foreach (var fund in source)
        {
            var known = byKey.GetValueOrDefault(KeyOf(fund)) ?? byCode.GetValueOrDefault(fund.Code);
            if (codes.Contains(fund.Code))
            {
                if (known is not { State: FoundFundState.Ours } || known.OurCode != fund.Code || known.Page != fund.Page) remember.Add(ToFound(fund, FoundFundState.Ours, fund.Code));
                continue;
            }

            if (known is { State: not FoundFundState.Ours }) continue;
            if (fund.Country is { } country && country != Egypt)
            {
                remember.Add(ToFound(fund, FoundFundState.Ignored, null));
                continue;
            }

            var match = known is { OurCode: { } before } && codes.Contains(before) ? new(before, true, $"the source's own number is the same, only the code changed from {known.Code}", 1) : matcher.Closest(ToIdentity(fund));
            remember.Add(ToFound(fund, FoundFundState.Reported, match is { IsSame: true } ? match.Code : null));
            reported.Add(fund.Code);
            notes.Add(Describe(fund, match));
        }

        return new(remember, reported, notes, waiting);
    }

    public static string Describe(SourceFund fund, FundMatch? match)
    {
        var name = fund.NameEn is null ? fund.NameAr : $"{fund.NameAr} | {fund.NameEn}";
        return match switch
        {
            { IsSame: true } => $"{fund.Code}: probably the same as {match.Code}, {match.Reason}. {name}",
            { } => $"{fund.Code}: new. The closest of ours is {match.Code}: {match.Reason}. {name}",
            _ => $"{fund.Code}: new. {name}"
        };
    }

    public static FoundFund ToFound(SourceFund fund, FoundFundState state, string? ourCode) => new(KeyOf(fund), fund.Code, fund.NameAr, state, ourCode, fund.Page ?? "");

    public static FundIdentity ToIdentity(SourceFund fund) =>
        new(fund.Code, fund.NameAr, fund.NameEn, fund.Currency, fund.ManagerCode, fund.IsShariah, FundClassifier.Classify(fund.Kind, fund.Currency, fund.NameAr, fund.NameEn, null)?.Top);

    public static FundIdentity ToIdentity(Fund fund, IReadOnlyCollection<FundCategory> categories) =>
        new(fund.Code, fund.OfficialNameAr, fund.OfficialNameEn, fund.Currency, fund.AssetManager?.Code, fund.IsShariah, categories.FirstOrDefault(x => x.Id == fund.Category?.FundCategoryId)?.Slug);

    private static string KeyOf(SourceFund fund) => fund.Id > 0 ? fund.Id.ToString(CultureInfo.InvariantCulture) : $"code:{fund.Code}";
}
