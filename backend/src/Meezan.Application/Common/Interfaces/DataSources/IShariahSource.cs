using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IShariahSource
{
    /// <summary>Every stock of the feed. Empty when it fails.</summary>
    Task<IReadOnlyList<SourceShariah>> GetAsync(CancellationToken cancellationToken = default);
}
