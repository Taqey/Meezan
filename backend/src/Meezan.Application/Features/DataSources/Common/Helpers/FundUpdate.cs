using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Enums.Funds;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>The prices to store for a fund, and what a fund starts with when an admin adds it. Nothing but prices is refreshed later.</summary>
public static class FundUpdate
{
    /// <summary>Past this many times the last price it is a mix-up of pounds and piasters, not a move.</summary>
    private const decimal WrongUnit = 10;

    /// <summary>A fund that moved more than this since our last price is looked at by a person first.</summary>
    private const decimal WildMove = 0.30m;
    private const decimal WildSteadyMove = 0.10m;

    /// <summary>After this long the fund may really have moved that far, and it must not stay stuck.</summary>
    private const int LongGapDays = 90;

    /// <summary>The price of the page, when it is one to store. Otherwise the note says why not, or nothing when we already have it.</summary>
    public static async Task<PricePoint?> NewDayAsync(Fund fund, SourceFund from, DateOnly today, IPriceGaps gaps, Action<string> note, Action<string> skip, CancellationToken cancellationToken)
    {
        var ours = fund.Performance;
        if (from.Price is not { } value || from.PriceOn is not { } day)
        {
            skip($"{fund.Code}: REVIEW, no price with a day at the source{(ours is null ? "" : $", so the one of {ours.PriceOn:yyyy-MM-dd} stays")}.");
            return null;
        }

        var point = PriceCleaner.FixUnits([new(day, value)], ours?.Price ?? value, text => note($"{fund.Code}: {text}"))[0];
        if (Refusal(fund.Code, ours, point, from.Kind, today) is { } reason)
        {
            skip(reason);
            return null;
        }

        var found = await gaps.CompareAsync(fund.Code, [point], cancellationToken);
        return found.Missing.Concat(found.Different).Cast<PricePoint?>().FirstOrDefault();
    }

    private static string? Refusal(string code, FundPerformance? ours, PricePoint point, string? kind, DateOnly today)
    {
        if (point.Day > today) return $"{code}: REVIEW, the price is of {point.Day:yyyy-MM-dd}, which has not come.";
        if (ours is null) return null;
        if (point.Day < ours.PriceOn) return $"{code}: the last price at the source is of {point.Day:yyyy-MM-dd}, older than ours of {ours.PriceOn:yyyy-MM-dd}.";
        var (move, limit) = (Math.Abs(point.Price / ours.Price - 1), FundKinds.IsSteady(kind) ? WildSteadyMove : WildMove);
        var isWild = move > limit && point.Day.DayNumber - ours.PriceOn.DayNumber < LongGapDays;
        return isWild || point.Price > ours.Price * WrongUnit || point.Price < ours.Price / WrongUnit ? $"{code}: REVIEW, the source says {point.Price:0.####} on {point.Day:yyyy-MM-dd} and our last price is {ours.Price:0.####} on {ours.PriceOn:yyyy-MM-dd}." : null;
    }

    /// <summary>For a fund that is being added: official names, and risk, fee and minimum where it has none.</summary>
    public static void ApplyDetails(Fund fund, SourceFund from)
    {
        (fund.OfficialNameAr, fund.OfficialNameEn, fund.Currency) = (from.NameAr, from.NameEn ?? fund.OfficialNameEn, from.Currency);
        (fund.RiskLevel, fund.ManagementFeePct, fund.InceptionOn) = (fund.RiskLevel ?? from.RiskLevel, fund.ManagementFeePct ?? from.FeePct, fund.InceptionOn ?? from.InceptionOn);
        if (fund.MinimumAr is null) (fund.MinimumAr, fund.MinimumEn) = MinimumInvestment.Read(from.Minimum, from.Currency);
        if (fund.Performance is { } numbers) numbers.Size = from.Size ?? numbers.Size;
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
}
