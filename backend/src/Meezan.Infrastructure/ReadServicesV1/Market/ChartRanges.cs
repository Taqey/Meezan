using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Domain.Market.Rules;

namespace Meezan.Infrastructure.ReadServicesV1.Market;

internal static class ChartRanges
{
    /// <summary>The ranges the stored history covers.</summary>
    public static async Task<IReadOnlyList<ChartRange>> OfferedAsync(this IPriceSeriesReadService prices, PriceSeriesKind kind, string code, CancellationToken cancellationToken) =>
        await prices.GetSpanAsync(kind, code, cancellationToken) is { } known
            ? [.. PriceChart.Offered(known.First, known.Last).Select(span => Enum.Parse<ChartRange>(span.ToString()))]
            : [];
}
