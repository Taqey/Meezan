using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market;

internal static class ChartRanges
{
    /// <summary>The ranges the stored history covers.</summary>
    public static async Task<IReadOnlyList<ChartRange>> OfferedAsync(this IPriceSeriesReadService prices, PriceSeriesKind kind, string code, CancellationToken cancellationToken) =>
        await prices.GetSpanAsync(kind, code, cancellationToken) is { } known
            ? [.. PriceChart.Offered(known.First, known.Previous, known.Last).Select(span => Enum.Parse<ChartRange>(span.ToString()))]
            : [];
}
