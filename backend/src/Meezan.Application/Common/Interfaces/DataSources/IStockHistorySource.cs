using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IStockHistorySource
{
    /// <summary>Daily closes of one share, about <paramref name="years"/> years back. Waits before it asks, so callers only loop. Never throws for a source that fails.</summary>
    Task<SourceStockHistory> GetAsync(string ticker, int years, CancellationToken cancellationToken = default);
}
