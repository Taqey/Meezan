using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Assistant.Common.Helpers;

/// <summary>The funds of a bucket, best FairScore first.</summary>
public static class FundPicks
{
    public const int Count = 6;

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

    public static IEnumerable<FundCard> For(AssetClass bucket, bool shariahOnly, IEnumerable<FundCard> funds) => funds
        .Where(f => Belongs(bucket, f) && (!shariahOnly || f.IsShariah))
        .OrderBy(f => f.ReturnYtd is null)
        .ThenByDescending(f => f.Score ?? decimal.MinValue)
        .ThenByDescending(f => f.ReturnYtd ?? decimal.MinValue)
        .ThenBy(f => f.Code)
        .Take(Count);

    /// <summary>Core follows an index; growth is every other fund of stocks.</summary>
    private static bool Belongs(AssetClass bucket, FundCard fund) => bucket switch
    {
        AssetClass.Core => fund.TracksIndex,
        AssetClass.Sat => !fund.TracksIndex && (fund.Category.StartsWith("equity", StringComparison.Ordinal) || fund.Category.StartsWith("sector-", StringComparison.Ordinal)),
        AssetClass.Balanced => fund.Category == "balanced",
        AssetClass.Fi => fund.Category == "money-market",
        AssetClass.CapitalPreservation => fund.Category == "capital-preservation",
        AssetClass.Gold => fund.Category == "gold",
        _ => false,
    };
}
