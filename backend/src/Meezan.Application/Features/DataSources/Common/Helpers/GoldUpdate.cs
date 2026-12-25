using Meezan.Application.Common;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Services.Gold;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class GoldUpdate
{
    /// <summary>Stores what the page says when it can be believed. False when it cannot, and then the last price is not touched.</summary>
    public static async Task<bool> TryApplyAsync(IUnitOfWork work, SourceGold? page, IGoldHistory history, SyncTally tally, DateTime now, CancellationToken cancellationToken)
    {
        if (page is null)
        {
            tally.Skip("REVIEW: the page gave nothing, or it no longer has the shape we know. The last price stays.");
            return false;
        }

        var quote = await work.System.GetGoldAsync(GoldPrices.Base, cancellationToken);
        if (GoldCheck.Problem(page, quote, now) is { } problem)
        {
            tally.Skip($"REVIEW: not stored, {problem} The last price stays.");
            return false;
        }

        if (quote?.PricedAt >= page.AtUtc)
        {
            tally.Note("The source has no newer price.");
            return true;
        }

        if (GoldCheck.Jump(page, quote) is { } jump && Math.Abs(jump) > GoldCheck.WorthALook) tally.Note($"REVIEW: stored, and it moved {jump:P1} since {quote!.PricedOn:yyyy-MM-dd}.");
        if (quote is null) work.System.Add(quote = new GoldQuote { Karat = GoldPrices.Base, Source = page.Source });
        (quote.PricePerGram, quote.BuyPerGram, quote.PricedAt, quote.PricedOn, quote.Source, quote.UpdatedAt) = (page.Sell, page.Buy, page.AtUtc, CairoTime.DayOf(page.AtUtc), page.Source, now);

        var before = await history.GetMissingAsync(cancellationToken);
        if (before.Count > 0) tally.Note($"{before.Count} earlier days were added once, up to {before[^1].Day:yyyy-MM-dd}.");
        work.Enqueue(new PricesRecorded(PriceSeriesKind.Gold, GoldSeries.Code, [.. before.Where(x => x.Day < quote.PricedOn), new(quote.PricedOn, page.Sell)]));
        tally.Updated.Add(GoldSeries.Code);
        return true;
    }
}
