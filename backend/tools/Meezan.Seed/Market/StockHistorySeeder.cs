using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Meezan.Infrastructure.Persistence.Sql;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using System.Globalization;
using System.Text.Json;

namespace Meezan.Seed.Market;

/// <summary>Daily closes: first the saved history, then about a hundred shares from the static file of the old site. A day that is already stored is never replaced.</summary>
internal sealed class StockHistorySeeder(MeezanDbContext sql, MeezanMongoContext mongo, PriceSeriesStore prices, SourceFiles files, SeedLog log, DateTime now)
{
    private const decimal LargestGap = 1.6m;

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var history = files.Repository("web", "public", "data", "egx-history.json");
        var days = history.Items("dates").Select(x => DateOnly.ParseExact(x.GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture)).ToList();
        var quotes = await sql.Stocks.Where(x => x.Quote != null).Select(x => new { x.Ticker, x.Quote!.Price, x.Quote.AsOf }).ToDictionaryAsync(x => x.Ticker, cancellationToken);
        var (stocks, points, actions, toReview) = (0, 0, 0, 0);

        foreach (var (ticker, saved) in SavedStockHistory.Read(files).Where(x => quotes.ContainsKey(x.Key))) points += await AddMissingAsync(ticker, saved, cancellationToken);

        foreach (var item in history.Items("stocks"))
        {
            var ticker = item.RequiredText("ticker");
            if (!quotes.TryGetValue(ticker, out var quote))
            {
                log.Reject($"Stock {ticker}: history skipped, there is no such stock now.");
                continue;
            }

            var raw = item.Items("pairs").Select(x => new PricePoint(days[x[0].GetInt32()], x[1].GetDecimal())).Where(x => x.Price > 0).OrderBy(x => x.Day).ToList();
            var ratio = quote.Price / raw[^1].Price;
            if (ratio is > LargestGap or < 1 / LargestGap)
            {
                log.Reject($"Stock {ticker}: history skipped, it ends at {raw[^1].Price:0.####} and the price is {quote.Price:0.####}.");
                continue;
            }

            var today = DateOnly.FromDateTime(quote.AsOf);
            if (raw[^1].Day < today) raw.Add(new PricePoint(today, quote.Price));
            var clean = PriceCleaner.DropSpikes(raw, SplitAdjuster.SmallestAction, reason => log.Reject($"Stock {ticker}: {reason}"));
            var (adjusted, adjustments) = SplitAdjuster.Adjust(clean);
            foreach (var adjustment in adjustments) log.Reject($"Stock {ticker}: earlier prices multiplied by {adjustment.Ratio:0.######}, corporate action on {adjustment.Day:yyyy-MM-dd} ({adjustment.Before:0.####} to {adjustment.After:0.####}).");
            toReview += PriceCleaner.ReportUnexplained(adjusted, SplitAdjuster.SmallestAction, reason => log.Reject($"Stock {ticker}: {reason}"));
            await WriteAuditAsync(ticker, adjustments, cancellationToken);
            (stocks, points, actions) = (stocks + 1, points + await AddMissingAsync(ticker, adjusted, cancellationToken), actions + adjustments.Count);
        }

        log.Reject("Index history skipped: the only file is EGX100EWI, which ends 18% above EGX 100, so it is another index.");
        log.Count("stocks in the old file", stocks);
        log.Count("new stock price days", points);
        log.Count("corporate actions", actions);
        log.Count("steps to review", toReview);
    }

    private async Task<int> AddMissingAsync(string ticker, List<PricePoint> points, CancellationToken cancellationToken)
    {
        var stored = (await prices.ReadAsync(PriceSeriesKind.Stock, ticker, points[0].Day, points[^1].Day, cancellationToken)).Select(x => x.Day).ToHashSet();
        var missing = points.Where(x => !stored.Contains(x.Day)).ToList();
        await prices.UpsertAsync(PriceSeriesKind.Stock, ticker, missing, cancellationToken);
        return missing.Count;
    }

    private async Task WriteAuditAsync(string ticker, List<SplitAdjustment> adjustments, CancellationToken cancellationToken)
    {
        foreach (var adjustment in adjustments)
        {
            var document = new AuditLogDocument
            {
                Id = $"split:{ticker}:{adjustment.Day:yyyy-MM-dd}",
                Entity = "StockPriceHistory",
                EntityId = ticker,
                ChangedBy = "Meezan.Seed",
                After = JsonSerializer.Serialize(adjustment),
                ChangedAt = now
            };
            await mongo.AuditLogs.ReplaceOneAsync(x => x.Id == document.Id, document, new ReplaceOptions { IsUpsert = true }, cancellationToken);
        }
    }
}
