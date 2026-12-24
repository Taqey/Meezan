using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IPriceSeriesReadService
{
    /// <summary>Daily prices from <paramref name="from"/> to <paramref name="to"/>, both included, oldest first. Empty when there are none.</summary>
    Task<IReadOnlyList<PricePoint>> ReadAsync(PriceSeriesKind kind, string code, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    /// <summary>The first and last day stored, or null. Cheap: decides which chart ranges are offered.</summary>
    Task<PriceSeriesSpan?> GetSpanAsync(PriceSeriesKind kind, string code, CancellationToken cancellationToken = default);
}
