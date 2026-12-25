namespace Meezan.Domain.Services.Stocks;

/// <summary>Why a share cannot be put into the portfolio models.</summary>
public enum StockRefusal
{
    NoHistory,

    /// <summary>Under two years of weekly returns.</summary>
    ShortHistory,

    /// <summary>Its price stands still or is missing too often, so its movement with the market cannot be measured.</summary>
    ThinTrading,

    /// <summary>A jump no trading day allows: a split or bonus issue the source did not correct.</summary>
    BrokenHistory,

    /// <summary>Priced in another currency than the amount and the index.</summary>
    ForeignCurrency
}
