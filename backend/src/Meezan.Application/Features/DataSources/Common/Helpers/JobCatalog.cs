using Meezan.Application.Features.DataSources.Commands.CheckNewFunds;
using Meezan.Application.Features.DataSources.Commands.FillFundGaps;
using Meezan.Application.Features.DataSources.Commands.FillIndexHistory;
using Meezan.Application.Features.DataSources.Commands.FillStockHistory;
using Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;
using Meezan.Application.Features.DataSources.Commands.RefreshGold;
using Meezan.Application.Features.DataSources.Commands.RefreshIndices;
using Meezan.Application.Features.DataSources.Commands.RefreshShariah;
using Meezan.Application.Features.DataSources.Commands.RefreshStockFundamentals;
using Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>
/// Every job there is. A job without a row in JobSettings uses its DefaultEnabled (off by default). Times are Cairo time.
/// Funds have three jobs, all at night: latest prices, filling historical NAV gaps, and checking for new funds.
/// </summary>
public static class JobCatalog
{
    private static readonly TimeSpan ThreeHours = TimeSpan.FromHours(3);
    private static readonly TimeSpan SixHours = TimeSpan.FromHours(6);

    /// <summary>A night missed because the machine was off is read when it comes back, up to an hour before the next one.</summary>
    private static readonly TimeSpan RestOfTheDay = TimeSpan.FromHours(23);

    public static IReadOnlyList<JobDefinition> All { get; } =
    [
        new(SyncNames.Quotes, "0 16 * * 0-4", () => new RefreshStockQuotesCommand(), SixHours),
        new(SyncNames.IndexHistory, "50 8 * * 6", () => new FillIndexHistoryCommand(), SixHours),
        new(SyncNames.StockHistory, "0 9 * * 6", () => new FillStockHistoryCommand(), SixHours),
        new(SyncNames.Indices, "10 16 * * 0-4", () => new RefreshIndicesCommand(), SixHours),
        new(SyncNames.Gold, "0 10,13,16,19,22 * * *", () => new RefreshGoldCommand(), ThreeHours),
        new(SyncNames.Accounts, "0 9 1 1,4,7,10 *", () => new RefreshStockFundamentalsCommand(), SixHours, DefaultEnabled: false),
        new(SyncNames.Shariah, "0 6 1 1,4,7,10 *", () => new RefreshShariahCommand(), SixHours),
        new(SyncNames.FundPrices, "0 1 * * *", () => new RefreshFundPricesCommand(), RestOfTheDay),
        new(SyncNames.FundGaps, "15 1 * * *", () => new FillFundGapsCommand(), RestOfTheDay),
        new(SyncNames.NewFunds, "30 1 * * *", () => new CheckNewFundsCommand(), RestOfTheDay)
    ];

    public static JobDefinition? Find(string name) => All.FirstOrDefault(x => x.Name == name);
}
