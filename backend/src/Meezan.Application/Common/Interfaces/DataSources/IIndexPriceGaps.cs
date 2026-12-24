using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IIndexPriceGaps
{
    /// <summary>Which of these closes we do not have, and which differ from ours by more than a rounding.</summary>
    Task<PriceGapsResult> CompareAsync(string code, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default);
}
