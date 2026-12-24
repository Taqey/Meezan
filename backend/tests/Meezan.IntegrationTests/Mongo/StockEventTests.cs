using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.IntegrationTests.Support;

namespace Meezan.IntegrationTests.Mongo;

[Collection(SqlCollection.Name)]
public sealed class StockEventTests(MongoDatabase database)
{
    private static readonly DateTime Seen = new(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 12, 24);
    private readonly StockEventStore _store = new(database.Context);

    [Fact]
    public async Task Sending_it_again_corrects_it_and_keeps_the_day_it_was_first_seen()
    {
        await _store.RecordAsync([Dividend("EVA", 28, 0.5m)], ["EVA"], Seen);
        await _store.RecordAsync([Dividend("EVA", 28, 0.6m)], ["EVA"], Seen.AddDays(3));

        Assert.Equal([new("EVA", new(2026, 12, 28), 0.6m, new(2026, 12, 30), new(2026, 12, 20))], await _store.GetUpcomingAsync(["EVA", "EVB"], Today));
    }

    [Fact]
    public async Task A_coming_dividend_that_moved_leaves_no_ghost_and_past_ones_stay()
    {
        await _store.RecordAsync([Dividend("EVC", 1, 1), Dividend("EVC", 28, 2), new("EVC", StockEventKind.Split, new(2026, 12, 29), Ratio: 0.5m)], ["EVC"], Seen);
        await _store.RecordAsync([Dividend("EVC", 30, 2)], ["EVC"], Seen);

        Assert.Equal([30, 1], (await _store.GetDividendsAsync("evc", 6)).Select(x => x.Day.Day));
        Assert.Equal([1, 29, 30], (await _store.ReadAsync("EVC", new(2026, 12, 1), new(2026, 12, 31))).Select(x => x.Day.Day));
    }

    [Fact]
    public async Task A_source_that_said_nothing_about_a_share_removes_nothing()
    {
        await _store.RecordAsync([Dividend("EVD", 28, 1)], ["EVD"], Seen);
        await _store.RecordAsync([], [], Seen);

        Assert.Single(await _store.GetDividendsAsync("EVD", 6));
    }

    private static StockEvent Dividend(string ticker, int day, decimal amount) => new(ticker, StockEventKind.Dividend, new(2026, 12, day), amount, new DateOnly(2026, 12, day).AddDays(2));
}
