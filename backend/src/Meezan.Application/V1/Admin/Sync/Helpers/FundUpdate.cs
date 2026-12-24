using Meezan.Application.V1.Admin.Funds.Helpers;
using Meezan.Application.V1.Admin.Sync.Interfaces;
using Meezan.Domain.Market;
using Meezan.Domain.Market.Rules;

namespace Meezan.Application.V1.Admin.Sync.Helpers;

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

    /// <summary>A sentence for the log when the price was not believed, otherwise null.</summary>
    public static string? ApplyPrice(Fund fund, SourceFund from, DateOnly today, DateTime now)
    {
        if (from.Price is not { } price) return $"{fund.Code}: no price at the source.";
        var numbers = fund.Performance;
        if (numbers is not null && (price > numbers.Price * WrongUnit || price < numbers.Price / WrongUnit)) return $"{fund.Code}: REVIEW, the source says {price:0.####} and the last price is {numbers.Price:0.####}.";

        var day = from.PriceOn is { } on && on < today ? on : today;
        if (numbers is not null && day < numbers.PriceOn) return $"{fund.Code}: the source has an older price, of {day:yyyy-MM-dd}.";
        numbers = fund.Performance ??= new FundPerformance();
        (numbers.Price, numbers.PriceOn, numbers.ChangePct, numbers.UpdatedAt) = (price, day, from.ChangePct, now);
        (numbers.Return1M, numbers.Return3M, numbers.Return6M) = (from.Return1M ?? numbers.Return1M, from.Return3M ?? numbers.Return3M, from.Return6M ?? numbers.Return6M);
        (numbers.Return1Y, numbers.Return3Y) = (from.Return1Y ?? numbers.Return1Y, from.Return3Y ?? numbers.Return3Y);
        return null;
    }

    /// <summary>Official names always; risk, fee and minimum only where we have none.</summary>
    public static void ApplyDetails(Fund fund, SourceFund from)
    {
        (fund.OfficialNameAr, fund.OfficialNameEn, fund.Currency) = (from.NameAr, from.NameEn ?? fund.OfficialNameEn, from.Currency);
        (fund.RiskLevel, fund.ManagementFeePct, fund.InceptionOn) = (fund.RiskLevel ?? from.RiskLevel, fund.ManagementFeePct ?? from.FeePct, fund.InceptionOn ?? from.InceptionOn);
        if (fund.MinimumAr is null) (fund.MinimumAr, fund.MinimumEn) = MinimumInvestment.Read(from.Minimum, from.Currency);
        if (fund.Performance is { } numbers) (numbers.Size, numbers.Score) = (from.Size ?? numbers.Size, from.Score ?? numbers.Score);
    }

    public static void ApplyAnalysis(Fund fund, SourceFundAnalysis analysis)
    {
        if (fund.Performance is not { } numbers) return;
        (numbers.Volatility, numbers.MaxDrawdown, numbers.Consistency) = (analysis.Volatility ?? numbers.Volatility, analysis.MaxDrawdown ?? numbers.MaxDrawdown, analysis.Consistency ?? numbers.Consistency);
    }

    /// <summary>Leaves a hand-made choice alone, and one that is already more exact than what the source says.</summary>
    public static void ApplyCategory(Fund fund, string? kind, IReadOnlyCollection<FundCategory> all, DateTime now)
    {
        if (fund.Category is { Origin: AssignmentOrigin.Manual } || all.FirstOrDefault(c => c.Slug == FundKindMap.CategoryOf(kind)) is not { } category) return;
        if (all.FirstOrDefault(c => c.Id == fund.Category?.FundCategoryId) is { } current && CategoryTree.IsInside(current, category, all)) return;
        fund.Category ??= new FundCategoryAssignment();
        (fund.Category.FundCategoryId, fund.Category.Origin, fund.Category.AssignedAt) = (category.Id, AssignmentOrigin.Auto, now);
    }

    /// <summary>What the source says differently about things only the admin decides.</summary>
    public static IEnumerable<string> Differences(Fund fund, SourceFund from)
    {
        if (from.IsShariah is { } isShariah && isShariah != fund.IsShariah) yield return $"{fund.Code}: the source says it is {(isShariah ? "" : "not ")}Shariah.";
        if (from.IsActive != fund.IsActive) yield return $"{fund.Code}: the source says it is {(from.IsActive ? "open" : "closed")}.";
    }
}
