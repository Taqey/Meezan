using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Interfaces.Persistence;

public interface IPriceSeriesWriter
{
    /// <summary>Adds or replaces the given days. Sending the same days again changes nothing.</summary>
    Task UpsertAsync(PriceSeriesKind kind, string code, IReadOnlyCollection<PricePoint> points, CancellationToken cancellationToken = default);
}
