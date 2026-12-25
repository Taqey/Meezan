using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Queries.GetGold;
using Meezan.Domain.Common;
using Meezan.Domain.Services.Gold;
using Meezan.Infrastructure.DataSources.Catalog;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market;

internal sealed class GoldReadService(IAssumptionReadService assumptions, IPriceSeriesReadService prices, IAppCache cache) : IGoldReadService
{
    /// <summary>A change from an older price is not a daily change.</summary>
    private const int OldestToCompare = 10;

    public async Task<GoldDto?> GetAsync(CancellationToken cancellationToken = default) =>
        await cache.GetOrCreateAsync("market:gold", CachePolicy.Market, [CacheTags.Assumptions], ReadAsync, cancellationToken);

    private async Task<GoldDto?> ReadAsync(CancellationToken cancellationToken)
    {
        var known = await assumptions.GetAsync(cancellationToken);
        if (known is not { Gold21: { } sell, GoldOn: { } on, GoldSource: { } source }) return null;

        var span = await prices.GetSpanAsync(PriceSeriesKind.Gold, GoldSeries.Code, cancellationToken);
        PricePoint? before = span is null ? null : (await prices.ReadAsync(PriceSeriesKind.Gold, GoldSeries.Code, on.AddDays(-OldestToCompare), on.AddDays(-1), cancellationToken)).Cast<PricePoint?>().LastOrDefault();
        var past = GoldHistoryCatalog.File;
        var hasPast = span?.First <= past.Days[^1].On;
        if (before?.Day <= past.Days[^1].On) before = null; // Two sites are a few pounds apart, and that is not a change of the price.
        return new(
            source, on, [.. GoldPrices.Karats.Select(k => new GoldPriceDto(k, Rounding.Money(GoldPrices.Of(sell, k)), known.GoldBuy21 is { } b ? Rounding.Money(GoldPrices.Of(b, k)) : null))],
            sell * GoldPrices.PoundGrams, await prices.OfferedAsync(PriceSeriesKind.Gold, GoldSeries.Code, cancellationToken), known.GoldAt, known.GoldBuy21 * GoldPrices.PoundGrams,
            before is { } from ? Rounding.Money((sell / from.Price - 1) * 100) : null, before?.Day, span?.First, hasPast ? past.Days[^1].On : null, hasPast ? past.Source : null);
    }
}
