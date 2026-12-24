namespace Meezan.Domain.Market.Rules;

/// <summary>From the source's kind of fund to our category. Which stocks an equity fund follows is not said there, so those need a person.</summary>
public static class FundKindMap
{
    /// <summary>Null when the source does not say.</summary>
    public static string? CategoryOf(string? kind) => kind?.Trim().ToLowerInvariant() switch
    {
        "money_market" => "money-market",
        "fixed_income" => "fixed-income-egp",
        "fixed_income_usd" => "fixed-income-usd",
        "balanced" => "balanced",
        "gold" => "gold",
        "commodities" => "silver",
        "capital_preservation" => "capital-preservation",
        "equity" or "index" => "equity",
        _ => null
    };
}
