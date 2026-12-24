using Meezan.Application.Features.DataSources.Commands.AddNewFunds;
using Meezan.Application.Features.DataSources.Commands.FillFundHistory;
using Meezan.Application.Features.DataSources.Commands.FillStockHistory;
using Meezan.Application.Features.DataSources.Commands.RefreshFundDetails;
using Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;
using Meezan.Application.Features.DataSources.Commands.RefreshIndices;
using Meezan.Application.Features.DataSources.Commands.RefreshShariah;
using Meezan.Application.Features.DataSources.Commands.RefreshStockFundamentals;
using Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>Every job there is. A job without a row in JobSettings is off.</summary>
public static class JobCatalog
{
    public static IReadOnlyList<JobDefinition> All { get; } =
    [
        new(SyncNames.Quotes, "0 16 * * 0-4", () => new RefreshStockQuotesCommand()),
        new(SyncNames.StockHistory, "0 9 * * 6", () => new FillStockHistoryCommand()),
        new(SyncNames.Indices, "10 16 * * 0-4", () => new RefreshIndicesCommand()),
        new(SyncNames.Accounts, "0 9 1 1,4,7,10 *", () => new RefreshStockFundamentalsCommand()),
        new(SyncNames.Shariah, "0 6 1 1,4,7,10 *", () => new RefreshShariahCommand()),
        new(SyncNames.FundPrices, "0 18 * * 0-4", () => new RefreshFundPricesCommand()),
        new(SyncNames.NewFunds, "0 5 * * 5", () => new AddNewFundsCommand()),
        new(SyncNames.FundDetails, "0 7 * * 5", () => new RefreshFundDetailsCommand()),
        new(SyncNames.FundHistory, "0 7 * * 6", () => new FillFundHistoryCommand())
    ];

    public static JobDefinition? Find(string name) => All.FirstOrDefault(x => x.Name == name);
}
