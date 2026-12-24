using Meezan.Application.V1.Admin.Sync;
using Meezan.Application.V1.Admin.Sync.Commands.AddNewFunds;
using Meezan.Application.V1.Admin.Sync.Commands.FillFundHistory;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshAccounts;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshFundDetails;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshFundPrices;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshIndices;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshQuotes;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshShariah;

namespace Meezan.Application.V1.Admin.Jobs;

/// <summary>Every job there is. A job without a row in JobSettings is off.</summary>
public static class JobCatalog
{
    public static IReadOnlyList<JobDefinition> All { get; } =
    [
        new(SyncNames.Quotes, "0 16 * * 0-4", () => new RefreshQuotesCommand()),
        new(SyncNames.Indices, "10 16 * * 0-4", () => new RefreshIndicesCommand()),
        new(SyncNames.Accounts, "0 9 1 1,4,7,10 *", () => new RefreshAccountsCommand()),
        new(SyncNames.Shariah, "0 6 1 1,4,7,10 *", () => new RefreshShariahCommand()),
        new(SyncNames.FundPrices, "0 18 * * 0-4", () => new RefreshFundPricesCommand()),
        new(SyncNames.NewFunds, "0 5 * * 5", () => new AddNewFundsCommand()),
        new(SyncNames.FundDetails, "0 7 * * 5", () => new RefreshFundDetailsCommand()),
        new(SyncNames.FundHistory, "0 7 * * 6", () => new FillFundHistoryCommand())
    ];

    public static JobDefinition? Find(string name) => All.FirstOrDefault(x => x.Name == name);
}
