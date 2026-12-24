using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.IntegrationTests.Support;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Meezan.IntegrationTests.Mongo;

[Collection(SqlCollection.Name)]
public sealed class PriceSeriesTests(MongoDatabase database)
{
    private readonly PriceSeriesStore _store = new(database.Context);

    [Fact]
    public async Task Sending_the_same_days_again_changes_nothing()
    {
        PricePoint[] points = [new(new(2025, 12, 31), 10.5m), new(new(2026, 1, 1), 10.75m), new(new(2026, 1, 4), 11)];

        await _store.UpsertAsync(PriceSeriesKind.Fund, "AAA", points);
        await _store.UpsertAsync(PriceSeriesKind.Fund, "aaa", points);

        Assert.Equal(points, await ReadAllAsync(PriceSeriesKind.Fund, "AAA"));
        Assert.Equal(2, await database.Context.PriceSeries.CountDocumentsAsync(x => x.Code == "AAA"));
    }

    [Fact]
    public async Task A_new_price_replaces_its_day_and_an_older_day_lands_in_order()
    {
        await _store.UpsertAsync(PriceSeriesKind.Stock, "BBB", [new(new(2026, 3, 5), 5), new(new(2026, 3, 9), 9)]);
        await _store.UpsertAsync(PriceSeriesKind.Stock, "BBB", [new(new(2026, 3, 9), 9.5m), new(new(2026, 3, 1), 1)]);

        Assert.Equal([new(new(2026, 3, 1), 1), new(new(2026, 3, 5), 5), new(new(2026, 3, 9), 9.5m)], await ReadAllAsync(PriceSeriesKind.Stock, "BBB"));
    }

    [Fact]
    public async Task Replacing_leaves_no_old_day_and_no_old_year()
    {
        await _store.UpsertAsync(PriceSeriesKind.Stock, "NEW", [new(new(2024, 5, 1), 20), new(new(2025, 5, 1), 21), new(new(2025, 5, 4), 22)]);
        await _store.UpsertAsync(PriceSeriesKind.Fund, "NEW", [new(new(2024, 5, 1), 7)]);

        await _store.ReplaceAsync(PriceSeriesKind.Stock, "new", [new(new(2025, 5, 4), 11), new(new(2026, 1, 4), 12)]);

        Assert.Equal([new(new(2025, 5, 4), 11), new(new(2026, 1, 4), 12)], await ReadAllAsync(PriceSeriesKind.Stock, "NEW"));
        Assert.Single(await ReadAllAsync(PriceSeriesKind.Fund, "NEW"));
    }

    [Fact]
    public async Task Reads_only_the_asked_range_across_a_leap_year()
    {
        await _store.UpsertAsync(PriceSeriesKind.Stock, "LEAP", [new(new(2024, 2, 29), 1), new(new(2024, 12, 31), 2), new(new(2025, 1, 1), 3), new(new(2025, 1, 2), 4)]);

        Assert.Equal([new(new(2024, 12, 31), 2), new(new(2025, 1, 1), 3)], await _store.ReadAsync(PriceSeriesKind.Stock, "LEAP", new(2024, 3, 1), new(2025, 1, 1)));
        Assert.Equal(new PriceSeriesSpan(new(2024, 2, 29), new(2025, 1, 1), new(2025, 1, 2)), await _store.GetSpanAsync(PriceSeriesKind.Stock, "LEAP"));
        Assert.Null(await _store.GetSpanAsync(PriceSeriesKind.Fund, "LEAP"));
    }

    [Fact]
    public async Task The_price_before_the_last_may_be_in_the_year_before()
    {
        await _store.UpsertAsync(PriceSeriesKind.Fund, "TURN", [new(new(2025, 12, 30), 1), new(new(2026, 1, 2), 2)]);
        await _store.UpsertAsync(PriceSeriesKind.Fund, "ONCE", [new(new(2026, 1, 2), 2)]);

        Assert.Equal(new PriceSeriesSpan(new(2025, 12, 30), new(2025, 12, 30), new(2026, 1, 2)), await _store.GetSpanAsync(PriceSeriesKind.Fund, "TURN"));
        Assert.Equal(new PriceSeriesSpan(new(2026, 1, 2), new(2026, 1, 2), new(2026, 1, 2)), await _store.GetSpanAsync(PriceSeriesKind.Fund, "ONCE"));
    }

    [Fact]
    public async Task Writers_that_meet_on_a_new_year_lose_nothing()
    {
        await Task.WhenAll(Enumerable.Range(0, 20).Select(i => _store.UpsertAsync(PriceSeriesKind.Index, "RACE", [new(new DateOnly(2026, 1, 1).AddDays(i), i + 1)])));

        Assert.Equal(Enumerable.Range(1, 20).Select(x => (decimal)x), (await ReadAllAsync(PriceSeriesKind.Index, "RACE")).Select(x => x.Price));
    }

    [Fact]
    public async Task Indexes_are_unique_or_expire_as_planned()
    {
        await database.Context.EnsureIndexesAsync();

        var prices = await IndexesAsync("price_series");
        Assert.Contains(prices, x => x["key"].AsBsonDocument.ToJson() == """{ "kind" : 1, "code" : 1, "year" : 1 }""" && x["unique"].ToBoolean());
        Assert.Contains(await IndexesAsync("sync_runs"), x => x.GetValue("expireAfterSeconds", 0).ToInt32() == 90 * 86400);
        Assert.Contains(await IndexesAsync("raw_imports"), x => x.GetValue("expireAfterSeconds", 0).ToInt32() == 30 * 86400);
    }

    private Task<IReadOnlyList<PricePoint>> ReadAllAsync(PriceSeriesKind kind, string code) => _store.ReadAsync(kind, code, new(2000, 1, 1), new(2030, 1, 1));

    private async Task<List<BsonDocument>> IndexesAsync(string collection) =>
        await (await database.Context.Database.GetCollection<BsonDocument>(collection).Indexes.ListAsync()).ToListAsync();
}
