using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IGoldHistory
{
    /// <summary>The published days before our first reading. Empty once they are stored.</summary>
    Task<IReadOnlyList<PricePoint>> GetMissingAsync(CancellationToken cancellationToken = default);
}
