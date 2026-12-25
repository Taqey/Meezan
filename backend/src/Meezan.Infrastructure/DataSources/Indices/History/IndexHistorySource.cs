using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.BackgroundJobs;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Stocks.History;

namespace Meezan.Infrastructure.DataSources.Indices.History;

/// <summary>Daily closes of an index from the same charts as the shares, one at a time. An index without a name there is unknown; none stands in for another.</summary>
internal sealed class IndexHistorySource(StockHistoryClient client, SourcePace pace, JobOptions jobs) : IIndexHistorySource
{
    private const int TradingDaysInYear = 250;

    public async Task<SourceStockHistory> GetAsync(string code, int years, CancellationToken cancellationToken = default)
    {
        if (!jobs.IsOn) return new(StockHistoryOutcome.Refused, [], "Sources are off on this machine.");
        if (IndexSymbols.Find(code) is not { } symbol) return new(StockHistoryOutcome.Unknown, [], "no name at the source");
        await Task.Delay(pace.BetweenPages, cancellationToken);
        return await client.GetAsync(IndexSymbols.Exchange + symbol, years * TradingDaysInYear, cancellationToken);
    }
}
