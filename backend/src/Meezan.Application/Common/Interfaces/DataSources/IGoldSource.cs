using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IGoldSource
{
    /// <summary>One request. Null when the page gave nothing or no longer has the shape we know.</summary>
    Task<SourceGold?> GetAsync(CancellationToken cancellationToken = default);
}
