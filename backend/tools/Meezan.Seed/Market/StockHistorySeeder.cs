using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Seed.Market;

/// <summary>
/// Daily closes of shares and indices, dividends and detected splits of shares, from the files saved after the last fetch. Each history comes from one source, so a share
/// that already has a stored history that differs is left as it is: the stored one is newer than the file.
/// </summary>
internal sealed class StockHistorySeeder(MeezanDbContext sql, PriceSeriesStore prices, StockEventStore events, SourceFiles files, SeedLog log)
{
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var known = await sql.Stocks.Select(x => x.Ticker).ToHashSetAsync(cancellationToken);
        var (stocks, points) = (0, 0);
        foreach (var (ticker, saved) in SavedHistory.Read(files, PriceSeriesKind.Stock))
        {
            if (!known.Contains(ticker))
            {
                log.Reject($"Stock {ticker}: history skipped, there is no such stock now.");
                continue;
            }

            if (await prices.GetSpanAsync(PriceSeriesKind.Stock, ticker, cancellationToken) is not null) continue;
            await prices.UpsertAsync(PriceSeriesKind.Stock, ticker, saved, cancellationToken);
            (stocks, points) = (stocks + 1, points + saved.Count);
        }

        var indices = 0;
        foreach (var (code, saved) in SavedHistory.Read(files, PriceSeriesKind.Index))
        {
            if (await prices.GetSpanAsync(PriceSeriesKind.Index, code, cancellationToken) is not null) continue;
            await prices.UpsertAsync(PriceSeriesKind.Index, code, saved, cancellationToken);
            indices++;
        }

        var happened = SavedStockEvents.Read(files).Where(x => known.Contains(x.Event.Ticker)).ToList();
        foreach (var day in happened.GroupBy(x => x.SeenAt)) await events.RecordAsync([.. day.Select(x => x.Event)], [], day.Key, cancellationToken);

        log.Count("stocks given a history", stocks);
        log.Count("stock price days", points);
        log.Count("indices given a history", indices);
        log.Count("dividends and splits", happened.Count);
    }
}
