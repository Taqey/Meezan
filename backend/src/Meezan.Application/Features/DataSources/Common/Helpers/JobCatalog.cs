using Meezan.Application.Features.DataSources.Commands.AddNewFunds;
using Meezan.Application.Features.DataSources.Commands.FillFundHistory;
using Meezan.Application.Features.DataSources.Commands.RefreshFundDetails;
using Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;
using Meezan.Application.Features.DataSources.Commands.RefreshIndices;
using Meezan.Application.Features.DataSources.Commands.RefreshShariah;
using Meezan.Application.Features.DataSources.Commands.RefreshStockFundamentals;
using Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>
/// Every job there is. A job without a row in JobSettings is off. Times are Cairo time.
/// Funds are read at night: prices and new funds every night, and the two that ask about every fund at length once a week, to go easy on the source.
/// </summary>
public static class JobCatalog
{
    private static readonly TimeSpan SixHours = TimeSpan.FromHours(6);

    /// <summary>A night missed because the machine was off is read when it comes back, up to an hour before the next one.</summary>
    private static readonly TimeSpan RestOfTheDay = TimeSpan.FromHours(23);

    public static IReadOnlyList<JobDefinition> All { get; } =
    [
        new(SyncNames.Quotes, "0 16 * * 0-4", () => new RefreshStockQuotesCommand(), SixHours),
        new(SyncNames.Indices, "10 16 * * 0-4", () => new RefreshIndicesCommand(), SixHours),
        new(SyncNames.Accounts, "0 9 1 1,4,7,10 *", () => new RefreshStockFundamentalsCommand(), SixHours),
        new(SyncNames.Shariah, "0 6 1 1,4,7,10 *", () => new RefreshShariahCommand(), SixHours),
        new(SyncNames.FundPrices, "0 1 * * *", () => new RefreshFundPricesCommand(), RestOfTheDay),
        new(SyncNames.NewFunds, "30 1 * * *", () => new AddNewFundsCommand(), RestOfTheDay),
        new(SyncNames.FundDetails, "45 1 * * 5", () => new RefreshFundDetailsCommand(), RestOfTheDay),
        new(SyncNames.FundHistory, "45 1 * * 6", () => new FillFundHistoryCommand(), RestOfTheDay)
    ];

    public static JobDefinition? Find(string name) => All.FirstOrDefault(x => x.Name == name);
}
