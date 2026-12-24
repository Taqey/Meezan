using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Interfaces.Persistence;

public interface IPriceSeriesWriter
{
    /// <summary>Adds or replaces the given days. Sending the same days again changes nothing.</summary>
    Task UpsertAsync(PriceSeriesKind kind, string code, IReadOnlyCollection<PricePoint> points, CancellationToken cancellationToken = default);

    /// <summary>Makes these days the whole history: any other day we hold is gone.</summary>
    Task ReplaceAsync(PriceSeriesKind kind, string code, IReadOnlyCollection<PricePoint> points, CancellationToken cancellationToken = default);
}
