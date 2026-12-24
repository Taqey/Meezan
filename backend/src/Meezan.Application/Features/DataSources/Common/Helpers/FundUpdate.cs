using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Enums.Funds;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>Copies what the source knows onto a fund, without touching what the admin owns.</summary>
public static class FundUpdate
{
    /// <summary>Past this many times the last price it is a mix-up of pounds and piasters, not a move.</summary>
    private const decimal WrongUnit = 10;

    /// <summary>With less than half of our funds, or half of them without a price, the answer is broken and nothing is written.</summary>
    public static bool IsUsable(IReadOnlyCollection<Fund> funds, IReadOnlyDictionary<string, SourceFund> source)
    {
        var known = funds.Where(f => source.ContainsKey(f.Code)).ToList();
        return known.Count > 0 && known.Count * 2 >= funds.Count && known.Count(f => source[f.Code].Price is null) * 2 <= known.Count;
    }

    /// <summary>
    /// The days to store out of the source's recent history. Its undated current price is never used: in December it was still the one of October.
    /// Nothing comes back, and the note says why, when the prices cannot be believed or are older than ours.
    /// </summary>
    public static async Task<IReadOnlyList<PricePoint>> NewDaysAsync(Fund fund, IReadOnlyList<PricePoint> points, IPriceGaps gaps, Action<string> skip, CancellationToken cancellationToken)
    {
        var ours = fund.Performance;
        if (points.Count == 0)
        {
            skip($"{fund.Code}: REVIEW, no price with a date at the source{(ours is null ? "" : $", so the one of {ours.PriceOn:yyyy-MM-dd} stays")}.");
            return [];
        }

        var last = points[^1];
        if (ours is not null && last.Day < ours.PriceOn)
        {
            skip($"{fund.Code}: the last price at the source is of {last.Day:yyyy-MM-dd}, older than ours of {ours.PriceOn:yyyy-MM-dd}.");
            return [];
        }

        if (ours is not null && (last.Price > ours.Price * WrongUnit || last.Price < ours.Price / WrongUnit))
        {
            skip($"{fund.Code}: REVIEW, the source says {last.Price:0.####} and our last price is {ours.Price:0.####}.");
            return [];
        }

        // An older day that differs stays as we cleaned it; the last one may have been corrected at the source.
        var found = await gaps.CompareAsync(fund.Code, points, cancellationToken);
        return [.. found.Missing, .. found.Different.Where(p => p.Day == last.Day)];
    }

    /// <summary>The source's own returns, only until our prices reach back far enough. The stored prices replace them by the rule of the chart.</summary>
    public static void ApplyProviderReturns(FundPerformance numbers, SourceFund from)
    {
        if (numbers.Return1YSource != ReturnSource.History && from.Return1Y is { } year) (numbers.Return1Y, numbers.Return1YSource) = (year, ReturnSource.Provider);
        if (numbers.Return3YSource != ReturnSource.History && from.Return3Y is { } three) (numbers.Return3Y, numbers.Return3YSource) = (three, ReturnSource.Provider);
    }

    /// <summary>Official names always; risk, fee and minimum only where we have none.</summary>
    public static void ApplyDetails(Fund fund, SourceFund from)
    {
        (fund.OfficialNameAr, fund.OfficialNameEn, fund.Currency) = (from.NameAr, from.NameEn ?? fund.OfficialNameEn, from.Currency);
        (fund.RiskLevel, fund.ManagementFeePct, fund.InceptionOn) = (fund.RiskLevel ?? from.RiskLevel, fund.ManagementFeePct ?? from.FeePct, fund.InceptionOn ?? from.InceptionOn);
        if (fund.MinimumAr is null) (fund.MinimumAr, fund.MinimumEn) = MinimumInvestment.Read(from.Minimum, from.Currency);
        if (fund.Performance is not { } numbers) return;
        numbers.Size = from.Size ?? numbers.Size;
        ApplyProviderReturns(numbers, from);
    }

    public static void ApplyAnalysis(Fund fund, SourceFundAnalysis analysis)
    {
        if (fund.Performance is not { } numbers) return;
        (numbers.Volatility, numbers.MaxDrawdown, numbers.Consistency) = (analysis.Volatility ?? numbers.Volatility, analysis.MaxDrawdown ?? numbers.MaxDrawdown, analysis.Consistency ?? numbers.Consistency);
    }

    /// <summary>Leaves a hand-made choice alone, and one that is already more exact than what the source tells, unless the kind itself changed.</summary>
    public static void ApplyCategory(Fund fund, SourceFund from, IReadOnlyCollection<FundCategory> all, IReadOnlyCollection<MarketIndex> indices, DateTime now)
    {
        if (fund.Category is { Origin: AssignmentOrigin.Manual }) return;
        if (FundClassifier.Classify(from.Kind, from.Currency, from.NameAr, from.NameEn, from.DescriptionAr) is not { } found) return;
        if (all.FirstOrDefault(c => c.Slug == found.Top) is not { } top) return;
        var category = all.FirstOrDefault(c => c.Slug == found.Category) ?? top;
        if (all.FirstOrDefault(c => c.Id == fund.Category?.FundCategoryId) is { } current && current != top && CategoryTree.IsInside(current, top, all) && !CategoryTree.IsInside(category, current, all)) return;
        if (fund.Category?.FundCategoryId == category.Id) return;
        fund.Category ??= new FundCategoryAssignment();
        (fund.Category.FundCategoryId, fund.Category.Origin, fund.Category.AssignedAt) = (category.Id, AssignmentOrigin.Auto, now);
        fund.TracksIndexId ??= indices.FirstOrDefault(x => x.Code == found.IndexCode)?.Id;
    }

    /// <summary>What the source says differently about things only the admin decides.</summary>
    public static IEnumerable<string> Differences(Fund fund, SourceFund from)
    {
        if (from.IsShariah is { } isShariah && isShariah != fund.IsShariah) yield return $"{fund.Code}: the source says it is {(isShariah ? "" : "not ")}Shariah.";
        if (from.IsActive != fund.IsActive) yield return $"{fund.Code}: the source says it is {(from.IsActive ? "open" : "closed")}.";
    }
}
