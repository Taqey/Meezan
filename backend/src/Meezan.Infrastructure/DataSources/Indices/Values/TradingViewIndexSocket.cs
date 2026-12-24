using Meezan.Infrastructure.BackgroundJobs;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.DataSources.Indices.Values;

internal sealed class TradingViewIndexSocket(JobOptions jobs, ILogger<TradingViewIndexSocket> logger) : IIndexSocket
{
    public Task<MarketSnapshotQuote?> GetAsync(string symbol, CancellationToken cancellationToken) =>
        !jobs.IsOn ? Task.FromResult<MarketSnapshotQuote?>(null) : TradingViewWebSocketIndexClient.TryFetchAsync(symbol, logger, cancellationToken);
}
