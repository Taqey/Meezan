namespace Meezan.Application.V1.Money.Helpers;

public static class MoneyMarketFunds
{
    private static readonly string[] Words = ["نقد", "money market", "سيول"];

    /// <summary>The body has no field for it, so the user's own words for the place decide. Only money market funds count for emergencies.</summary>
    public static bool IsNamed(string? place) => place is not null && Words.Any(word => place.Contains(word, StringComparison.OrdinalIgnoreCase));
}
