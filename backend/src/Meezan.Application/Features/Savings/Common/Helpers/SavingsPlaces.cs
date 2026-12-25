using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Savings.Common.Helpers;

/// <summary>Where savings are kept: codes that the app sends and names in the user's language.</summary>
public static class SavingsPlaces
{
    public const string MoneyMarket = "moneyMarket";
    public const string GoldFund = "goldFund";
    public const string Jewellery = "jewellery";

    private static readonly HashSet<string> Codes =
        ["bank", "home", "wallet", "withinYear", "later", "unknown", "bars", Jewellery, GoldFund, MoneyMarket, "equityFund", "stocks"];

    public static bool IsKnown(string? place) => place is null || Codes.Contains(place);

    /// <summary>Where something bought for the plan sits.</summary>
    public static string Of(AssetClass bucket) => bucket switch
    {
        AssetClass.Fi => MoneyMarket,
        AssetClass.Gold => GoldFund,
        AssetClass.Stocks => "stocks",
        _ => "equityFund",
    };
}
