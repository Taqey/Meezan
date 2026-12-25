namespace Meezan.Infrastructure.DataSources.Catalog;

/// <summary>
/// The public page of gold prices in Egypt. Its robots.txt forbids nothing, and its terms are about subscriptions and trading and say nothing about reading prices (checked 24 December 2026).
/// </summary>
public static class GoldProvider
{
    public const string PageUrl = "https://market.isagha.com/prices";

    /// <summary>Who we are, said plainly.</summary>
    public const string UserAgent = "MeezanGold/1.0";

    /// <summary>Shown to the user beside the price.</summary>
    public const string Name = "iSagha";
}
