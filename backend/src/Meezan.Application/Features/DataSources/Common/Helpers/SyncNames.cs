namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>Names of the refreshes: the job, its line in the sync log, and its audit record.</summary>
public static class SyncNames
{
    public const string Quotes = "quotes";
    public const string IndexHistory = "index-history";
    public const string StockHistory = "stock-history";
    public const string Accounts = "accounts";
    public const string Indices = "indices";
    public const string Shariah = "shariah";
    public const string FundPrices = "fund-prices";
    public const string FundGaps = "fund-gaps";
    public const string Gold = "gold";
    public const string NewFunds = "new-funds";
    public const string AddedFunds = "added-funds";
}
