namespace Meezan.Infrastructure.DataSources.Indices.Values;

/// <summary>TradingView serves two of the indices over a web socket only.</summary>
public interface IIndexSocket
{
    Task<MarketSnapshotQuote?> GetAsync(string symbol, CancellationToken cancellationToken);
}
