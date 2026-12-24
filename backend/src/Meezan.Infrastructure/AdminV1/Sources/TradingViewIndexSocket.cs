using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Infrastructure.AdminV1.Jobs;
using Meezan.Infrastructure.Integrations.Scraping.Clients;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.AdminV1.Sources;

internal sealed class TradingViewIndexSocket(JobOptions jobs, ILogger<TradingViewIndexSocket> logger) : IIndexSocket
{
    public Task<MarketSnapshotQuote?> GetAsync(string symbol, CancellationToken cancellationToken) =>
        !jobs.IsOn ? Task.FromResult<MarketSnapshotQuote?>(null) : TradingViewWebSocketIndexClient.TryFetchAsync(symbol, logger, cancellationToken);
}
