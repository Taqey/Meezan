using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.BackgroundJobs;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Stocks.Quotes;

namespace Meezan.Infrastructure.DataSources.Stocks.History;

/// <summary>One share at a time, with the same wait between two questions as every other source.</summary>
internal sealed class StockHistorySource(StockHistoryClient client, SourcePace pace, JobOptions jobs) : IStockHistorySource
{
    private const string Exchange = "EGX:";
    private const int TradingDaysInYear = 250;

    public async Task<SourceStockHistory> GetAsync(string ticker, int years, CancellationToken cancellationToken = default)
    {
        if (!jobs.IsOn) return new(StockHistoryOutcome.Refused, [], "Sources are off on this machine.");
        await Task.Delay(pace.BetweenPages, cancellationToken);
        return await client.GetAsync(Exchange + TickerAliases.MarketScan.GetValueOrDefault(ticker, ticker), years * TradingDaysInYear, cancellationToken);
    }
}
