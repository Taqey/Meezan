using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;
using System.Text.Json;

namespace Meezan.Infrastructure.Persistence.Mongo;

public sealed class StockEventStore(MeezanMongoContext mongo) : IStockEventReadService, IStockEventWriter
{
    private static readonly string Dividend = Name(StockEventKind.Dividend);

    public async Task<IReadOnlyList<StockEvent>> ReadAsync(string ticker, DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
    {
        var (code, first, last) = (ticker.ToUpperInvariant(), At(from), At(to));
        return [.. (await mongo.StockEvents.Find(x => x.Ticker == code && x.Day >= first && x.Day <= last).SortBy(x => x.Day).ToListAsync(cancellationToken)).Select(ToEvent)];
    }

    public async Task<IReadOnlyList<StockEvent>> GetDividendsAsync(string ticker, int count, CancellationToken cancellationToken = default)
    {
        var code = ticker.ToUpperInvariant();
        return [.. (await mongo.StockEvents.Find(x => x.Ticker == code && x.Kind == Dividend).SortByDescending(x => x.Day).Limit(count).ToListAsync(cancellationToken)).Select(ToEvent)];
    }

    public async Task<IReadOnlyDictionary<string, decimal>> GetCashAsync(DateOnly after, DateOnly to, CancellationToken cancellationToken = default)
    {
        var (first, last) = (At(after), At(to));
        var found = await mongo.StockEvents.Find(x => x.Kind == Dividend && x.Day > first && x.Day <= last).Project(x => new { x.Ticker, x.Amount }).ToListAsync(cancellationToken);
        return found.GroupBy(x => x.Ticker).ToDictionary(x => x.Key, x => x.Sum(y => y.Amount ?? 0));
    }

    public async Task<IReadOnlyList<UpcomingDividend>> GetUpcomingAsync(IReadOnlyCollection<string> tickers, DateOnly today, CancellationToken cancellationToken = default)
    {
        if (tickers.Count == 0) return [];
        var now = At(today);
        var found = await mongo.StockEvents.Find(x => tickers.Contains(x.Ticker) && x.Kind == Dividend && x.Day > now).SortBy(x => x.Day).ToListAsync(cancellationToken);
        return [.. found.Select(x => new UpcomingDividend(x.Ticker, DateOnly.FromDateTime(x.Day), x.Amount ?? 0, ToDay(x.PaidOn), CairoTime.DayOf(x.FirstSeenAt)))];
    }

    public async Task RecordAsync(IReadOnlyCollection<StockEvent> events, IReadOnlyCollection<string> checkedTickers, DateTime seenAt, CancellationToken cancellationToken = default)
    {
        var ids = events.Select(IdOf).ToList();
        if (checkedTickers.Count > 0)
        {
            var today = At(CairoTime.DayOf(seenAt));
            await mongo.StockEvents.DeleteManyAsync(x => checkedTickers.Contains(x.Ticker) && x.Kind == Dividend && x.Day > today && !ids.Contains(x.Id), cancellationToken);
        }

        if (events.Count > 0) await mongo.StockEvents.BulkWriteAsync(events.Select(x => ToUpdate(x, seenAt)), cancellationToken: cancellationToken);
    }

    /// <summary>The day we first saw it stays what it was.</summary>
    private static UpdateOneModel<StockEventDocument> ToUpdate(StockEvent stockEvent, DateTime seenAt)
    {
        var id = IdOf(stockEvent);
        var update = Builders<StockEventDocument>.Update
            .Set(x => x.Ticker, stockEvent.Ticker.ToUpperInvariant()).Set(x => x.Kind, Name(stockEvent.Kind)).Set(x => x.Day, At(stockEvent.Day))
            .Set(x => x.Amount, stockEvent.Amount).Set(x => x.PaidOn, stockEvent.PaidOn is { } paid ? At(paid) : null)
            .Set(x => x.Ratio, stockEvent.Ratio).Set(x => x.IsApproximate, stockEvent.IsApproximate).SetOnInsert(x => x.FirstSeenAt, seenAt);
        return new(Builders<StockEventDocument>.Filter.Eq(x => x.Id, id), update) { IsUpsert = true };
    }

    public static StockEvent ToEvent(StockEventDocument x) => new(x.Ticker, Enum.Parse<StockEventKind>(x.Kind, ignoreCase: true), DateOnly.FromDateTime(x.Day), x.Amount, ToDay(x.PaidOn), x.Ratio, x.IsApproximate);

    private static string IdOf(StockEvent x) => $"{x.Ticker.ToUpperInvariant()}:{Name(x.Kind)}:{x.Day:yyyy-MM-dd}";

    private static string Name(StockEventKind kind) => JsonNamingPolicy.CamelCase.ConvertName(kind.ToString());

    private static DateTime At(DateOnly day) => day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    private static DateOnly? ToDay(DateTime? at) => at is { } known ? DateOnly.FromDateTime(known) : null;
}
