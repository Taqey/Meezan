namespace Meezan.Domain.Services.Shariah;

/// <summary>
/// Companies whose own Shariah board oversees them. That is enough to be compliant, so no standard or outside opinion is shown for them.
/// The list comes from the old site; a note at the source or the admin can add more.
/// </summary>
public static class ShariahBoards
{
    /// <summary>Stands in the list of who decided.</summary>
    public const string Key = "board";

    private static readonly HashSet<string> Tickers = new(StringComparer.OrdinalIgnoreCase)
    {
        "ADIB", // Abu Dhabi Islamic Bank
        "SAUD", // Al Baraka Bank
        "FAIT", // Faisal Islamic Bank, in pounds
        "FAITA", // Faisal Islamic Bank, in dollars
        "ATLC", // Al Tawfeek Leasing
        "AMIA", // Arab Moltaka Investments
    };

    public static bool Has(string ticker) => Tickers.Contains(ticker);
}
