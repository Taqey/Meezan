namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money;

/// <summary>Savings with gold by weight at what a shop pays now. Without a price its last value stays.</summary>
internal static class SavingsSql
{
    public const string Amount = """
        CASE WHEN a.Grams IS NOT NULL AND g.BuyPerGram IS NOT NULL THEN CAST(ROUND(a.Grams * g.BuyPerGram * a.Karat / 21, 2) AS decimal(18, 2)) ELSE a.Amount END AS Amount
        """;

    public const string From = "money.SavingsAccounts a LEFT JOIN market.GoldQuotes g ON g.Karat = 21";
}
