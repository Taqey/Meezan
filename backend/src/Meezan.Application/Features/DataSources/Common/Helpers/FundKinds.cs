namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class FundKinds
{
    private static readonly string[] Steady = ["money_market", "fixed_income", "fixed_income_usd"];

    /// <summary>Its price hardly moves in a day.</summary>
    public static bool IsSteady(string? kind) => Steady.Contains(kind?.ToLowerInvariant());
}
