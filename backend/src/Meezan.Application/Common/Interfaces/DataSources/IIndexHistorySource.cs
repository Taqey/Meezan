using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IIndexHistorySource
{
    /// <summary>Daily closes of one index, about <paramref name="years"/> years back. Waits before it asks. Never throws for a source that fails.</summary>
    Task<SourceStockHistory> GetAsync(string code, int years, CancellationToken cancellationToken = default);
}
