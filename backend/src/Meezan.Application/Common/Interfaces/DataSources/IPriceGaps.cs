using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IPriceGaps
{
    /// <summary>Which of these prices we do not have, and which differ from ours.</summary>
    Task<PriceGapsResult> CompareAsync(string fundCode, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default);
}
