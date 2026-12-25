using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Infrastructure.DataSources.Catalog;

namespace Meezan.Infrastructure.DataSources.Gold;

internal sealed class GoldHistory(IPriceSeriesReadService prices) : IGoldHistory
{
    public async Task<IReadOnlyList<PricePoint>> GetMissingAsync(CancellationToken cancellationToken = default)
    {
        var days = GoldHistoryCatalog.File.Days;
        var stored = await prices.GetSpanAsync(PriceSeriesKind.Gold, GoldSeries.Code, cancellationToken);
        return stored?.First <= days[0].On ? [] : [.. days.Select(x => new PricePoint(x.On, x.Sell))];
    }
}
