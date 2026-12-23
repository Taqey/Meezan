using Meezan.Application.Common.Interfaces.Integrations;

namespace Meezan.Infrastructure.AdminV1.Sources;

/// <summary>TradingView serves two of the indices over a web socket only.</summary>
public interface IIndexSocket
{
    Task<MarketSnapshotQuote?> GetAsync(string symbol, CancellationToken cancellationToken);
}
