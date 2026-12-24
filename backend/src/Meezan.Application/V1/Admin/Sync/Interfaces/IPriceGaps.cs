using Meezan.Application.Common.Interfaces.Persistence.V1;

namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public interface IPriceGaps
{
    /// <summary>Which of these prices we do not have, and which differ from ours.</summary>
    Task<PriceGapsResult> CompareAsync(string fundCode, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default);
}
