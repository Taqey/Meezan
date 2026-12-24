using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;

namespace Meezan.IntegrationTests.Outbox;

[Collection(SqlCollection.Name)]
public sealed class OutboxTests(MongoDatabase mongo)
{
    private static readonly PricePoint Price = new(new DateOnly(2026, 12, 23), 69.13m);

    [Fact]
    public async Task A_message_survives_a_crash_between_the_commit_and_the_dispatch()
    {
        using (var crashed = StorageHost.Build()) await EnqueueAsync(crashed, new PricesRecorded(PriceSeriesKind.Stock, "CRASH", [Price]));
        Assert.Empty(await PricesAsync("CRASH"));

        await RunAsync(() => ProcessedAsync("CRASH"));

        Assert.Equal([Price], await PricesAsync("CRASH"));
    }

    [Fact]
    public async Task A_message_taken_by_a_worker_that_died_comes_back_when_its_lease_ends()
    {
        using (var crashed = StorageHost.Build()) await EnqueueAsync(crashed, new PricesRecorded(PriceSeriesKind.Stock, "LEASED", [Price]));
        await SqlDatabase.ExecuteAsync("UPDATE app.OutboxMessages SET Attempts = 1, AvailableAt = DATEADD(second, 3, SYSUTCDATETIME()) WHERE Payload LIKE '%LEASED%'");

        await RunAsync(async () =>
        {
            Assert.Empty(await PricesAsync("LEASED"));
            return await ProcessedAsync("LEASED");
        }, checkOnce: true);
        await RunAsync(() => ProcessedAsync("LEASED"));

        Assert.Equal([Price], await PricesAsync("LEASED"));
        Assert.Equal(2, await SqlDatabase.ScalarAsync<int>("SELECT Attempts FROM app.OutboxMessages WHERE Payload LIKE '%LEASED%'"));
    }

    [Fact]
    public async Task Handling_a_message_twice_gives_the_same_result()
    {
        using (var host = StorageHost.Build())
        {
            await EnqueueAsync(host, new PricesRecorded(PriceSeriesKind.Stock, "TWICE", [Price]));
            await EnqueueAsync(host, new AuditRecorded("Stock", "TWICE", "admin", null, """{"a":1}""", SqlDatabase.Now));
        }

        await RunAsync(() => ProcessedAsync("TWICE"));
        await SqlDatabase.ExecuteAsync("UPDATE app.OutboxMessages SET ProcessedAt = NULL, AvailableAt = OccurredAt WHERE Payload LIKE '%TWICE%'");
        await RunAsync(() => ProcessedAsync("TWICE"));

        Assert.Equal([Price], await PricesAsync("TWICE"));
        Assert.Equal(1, await mongo.Context.AuditLogs.CountDocumentsAsync(x => x.EntityId == "TWICE"));
    }

    [Fact]
    public async Task A_broken_message_waits_and_does_not_block_the_others()
    {
        await SqlDatabase.ExecuteAsync("INSERT app.OutboxMessages (Type, Payload, OccurredAt, Attempts, AvailableAt) VALUES ('no.such-type', '{\"x\":\"BROKEN\"}', SYSUTCDATETIME(), 0, '2026-01-01')");
        using (var host = StorageHost.Build()) await EnqueueAsync(host, new PricesRecorded(PriceSeriesKind.Stock, "AFTER", [Price]));

        await RunAsync(() => ProcessedAsync("AFTER"));

        Assert.False(await ProcessedAsync("BROKEN"));
        Assert.Contains("no.such-type", await SqlDatabase.ScalarAsync<string>("SELECT LastError FROM app.OutboxMessages WHERE Payload LIKE '%BROKEN%'"));
        await SqlDatabase.ExecuteAsync("DELETE FROM app.OutboxMessages WHERE Payload LIKE '%BROKEN%'");
    }

    [Fact]
    public async Task Saving_evicts_the_cache_within_a_moment()
    {
        using var host = StorageHost.Build();
        await host.StartAsync();
        var cache = host.Services.GetRequiredService<IAppCache>();
        Assert.Equal(1, await Read(1));
        Assert.Equal(1, await Read(2));

        await EnqueueAsync(host, new CacheTagsChanged([CacheTags.Stock("ABUK"), CacheTags.Stocks]));

        await Eventually.TrueAsync(async () => await Read(3) == 3, "the worker wakes on the save, before its 5 second poll", 3);
        await host.StopAsync();

        async Task<int> Read(int value) => await cache.GetOrCreateAsync("abuk", CachePolicy.Detail, [CacheTags.Stock("ABUK")], _ => Task.FromResult(value));
    }

    private static async Task EnqueueAsync(IHost host, OutboxEvent message)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        work.Enqueue(message);
        await work.SaveChangesAsync();
    }

    private static async Task RunAsync(Func<Task<bool>> until, bool checkOnce = false)
    {
        using var host = StorageHost.Build();
        await host.StartAsync();
        if (checkOnce)
        {
            await Task.Delay(500);
            Assert.False(await until());
        }
        else
        {
            await Eventually.TrueAsync(until, "the outbox message is processed");
        }

        await host.StopAsync();
    }

    private static async Task<bool> ProcessedAsync(string text)
    {
        await using var context = SqlDatabase.NewContext();
        return !await context.OutboxMessages.AnyAsync(x => x.Payload.Contains(text) && x.ProcessedAt == null);
    }

    private async Task<IReadOnlyList<PricePoint>> PricesAsync(string code) =>
        await new Infrastructure.Persistence.Mongo.PriceSeriesStore(mongo.Context).ReadAsync(PriceSeriesKind.Stock, code, new(2026, 1, 1), new(2026, 12, 31));
}
