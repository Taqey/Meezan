using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Assistant.Common.Helpers;

/// <summary>The funds of a bucket, best FairScore first. One we cannot measure yet, such as a new one with a single price, is not recommended.</summary>
public static class FundPicks
{
    public const int Count = 6;

    private static readonly HashSet<string> DefensiveSectors = new(StringComparer.Ordinal)
    {
        "sector-consumer",
    };

    private static readonly HashSet<string> OffensiveSectors = new(StringComparer.Ordinal)
    {
        "sector-financial",
        "sector-real-estate",
        "sector-industrial",
        "sector-technology",
        "sector-ipo",
    };

    /// <summary>The bucket as the contract writes it. Stocks are not one: the app never picks a stock.</summary>
    public static AssetClass? BucketOf(string text) => text switch
    {
        "core" => AssetClass.Core,
        "sat" => AssetClass.Sat,
        "balanced" => AssetClass.Balanced,
        "fi" => AssetClass.Fi,
        "capital_preservation" => AssetClass.CapitalPreservation,
        "gold" => AssetClass.Gold,
        _ => null,
    };

    public static IEnumerable<FundCard> For(AssetClass bucket, bool shariahOnly, IEnumerable<FundCard> funds, RiskBand? band = null)
    {
        if (bucket == AssetClass.Sat) return SectorPicks(funds, band);

        return Rank(funds.Where(f => Belongs(bucket, f) && (!shariahOnly || f.IsShariah))).Take(Count);
    }

    /// <summary>
    /// Dedicated sector funds only (never general active equity). Egyptian sector funds carry no official Shariah ruling,
    /// so they are not silently hidden when Shariah-only is selected; the UI displays a mandatory Shariah disclaimer.
    /// </summary>
    private static IEnumerable<FundCard> SectorPicks(IEnumerable<FundCard> funds, RiskBand? band)
    {
        var sectors = funds.Where(f => f.ReturnYtd is not null && !f.TracksIndex && f.Category.StartsWith("sector-", StringComparison.Ordinal)).ToList();
        return band switch
        {
            RiskBand.Conservative => Rank(sectors.Where(f => DefensiveSectors.Contains(f.Category))).Take(Count),
            RiskBand.Growth => Rank(sectors.Where(f => OffensiveSectors.Contains(f.Category))).Take(Count),
            _ => Interleave(
                Rank(sectors.Where(f => DefensiveSectors.Contains(f.Category))).ToList(),
                Rank(sectors.Where(f => OffensiveSectors.Contains(f.Category))).ToList()),
        };
    }

    private static IEnumerable<FundCard> Interleave(IReadOnlyList<FundCard> defensive, IReadOnlyList<FundCard> offensive)
    {
        var result = new List<FundCard>(Count);
        var max = Math.Max(defensive.Count, offensive.Count);
        for (var i = 0; i < max && result.Count < Count; i++)
        {
            if (i < defensive.Count) result.Add(defensive[i]);
            if (i < offensive.Count && result.Count < Count) result.Add(offensive[i]);
        }

        return result;
    }

    private static IOrderedEnumerable<FundCard> Rank(IEnumerable<FundCard> funds) => funds
        .Where(f => f.ReturnYtd is not null)
        .OrderByDescending(f => f.Score ?? decimal.MinValue)
        .ThenByDescending(f => f.ReturnYtd)
        .ThenBy(f => f.Code);

    /// <summary>Core follows an index; sat uses dedicated sector funds only.</summary>
    private static bool Belongs(AssetClass bucket, FundCard fund) => bucket switch
    {
        AssetClass.Core => fund.TracksIndex,
        AssetClass.Sat => !fund.TracksIndex && fund.Category.StartsWith("sector-", StringComparison.Ordinal),
        AssetClass.Balanced => fund.Category == "balanced",
        AssetClass.Fi => fund.Category == "money-market",
        AssetClass.CapitalPreservation => fund.Category == "capital-preservation",
        AssetClass.Gold => fund.Category == "gold",
        _ => false,
    };
}
