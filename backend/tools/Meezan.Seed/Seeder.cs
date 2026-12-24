using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Seed.Market;
using Meezan.Seed.Reference;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace Meezan.Seed;

/// <summary>Creates the databases when they are missing and fills them. Running it again updates the same rows.</summary>
public sealed class Seeder(SeedOptions options)
{
    public async Task<SeedLog> RunAsync(CancellationToken cancellationToken = default)
    {
        options.EnsureSafe();
        var (started, log, files) = (DateTime.UtcNow, new SeedLog(), new SourceFiles(options));
        var client = new MongoClient(options.Storage.Mongo);
        var mongo = new MeezanMongoContext(client, options.Storage.MongoDatabase);
        await using var sql = new MeezanDbContext(new DbContextOptionsBuilder<MeezanDbContext>().UseMeezanSqlServer(options.Storage.Sql).Options);

        if (options.OnlyAddedFunds)
        {
            await new FundSeeder(sql, mongo, new PriceSeriesStore(mongo), files, log, started).RunAsync(onlyAdded: true, cancellationToken);
            Report(log, started);
            return log;
        }

        if (options.Reset)
        {
            Console.WriteLine("Dropping the development databases");
            await sql.Database.EnsureDeletedAsync(cancellationToken);
            await client.DropDatabaseAsync(options.Storage.MongoDatabase, cancellationToken);
        }

        Console.WriteLine("Schema");
        await sql.Database.MigrateAsync(cancellationToken);
        await mongo.EnsureIndexesAsync(cancellationToken);

        var prices = new PriceSeriesStore(mongo);
        Console.WriteLine("Rows");
        await new ReferenceSeeder(sql, files, log, started).RunAsync(cancellationToken);
        await new StockSeeder(sql, mongo, files, log, started).RunAsync(cancellationToken);
        await new FundSeeder(sql, mongo, prices, files, log, started).RunAsync(onlyAdded: false, cancellationToken);
        await new StockHistorySeeder(sql, prices, new StockEventStore(mongo), files, log).RunAsync(cancellationToken);

        var stored = await mongo.PriceSeries.Aggregate().Group(_ => 1, group => new { Years = group.Count(), Days = group.Sum(x => x.Days.Count) }).SingleAsync(cancellationToken);
        log.Count("stored price years", stored.Years);
        log.Count("stored price days", stored.Days);

        await mongo.SyncRuns.InsertOneAsync(new SyncRunDocument
        {
            Id = $"seed:{started:yyyyMMddHHmmssfff}",
            Source = "Meezan.Seed",
            StartedAt = started,
            FinishedAt = DateTime.UtcNow,
            Counts = log.Counts,
            Rejected = [.. log.Rejected]
        }, cancellationToken: cancellationToken);
        Report(log, started);
        return log;
    }

    private static void Report(SeedLog log, DateTime started)
    {
        Console.WriteLine($"Refused or corrected: {log.Rejected.Count}");
        foreach (var line in log.Rejected) Console.WriteLine($"  {line}");
        Console.WriteLine($"Done in {(DateTime.UtcNow - started).TotalSeconds:0} seconds");
    }
}
