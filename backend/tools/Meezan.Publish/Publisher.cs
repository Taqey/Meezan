using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Meezan.Publish;

/// <summary>Everything is written in one SQL transaction. MongoDB is filled before it is committed, so a failure leaves no half market in SQL.</summary>
public sealed class Publisher(PublishOptions options)
{
    /// <summary>Parents before children. Only tables without a person in them.</summary>
    private static readonly string[] Tables =
    [
        "[identity].[Roles]", "[app].[LegalDocuments]", "[app].[SystemSettings]", "[assistant].[Assumptions]", "[money].[ExpenseCategories]",
        "[market].[AssetManagers]", "[market].[Sectors]", "[market].[Indices]", "[market].[FundCategories]", "[market].[GoldQuotes]",
        "[market].[Stocks]", "[market].[StockQuotes]", "[market].[StockFundamentals]", "[market].[StockLevels]", "[market].[StockValuations]",
        "[market].[ShariahOpinions]", "[market].[ShariahVerdicts]", "[market].[IndexConstituents]",
        "[market].[Funds]", "[market].[FundPerformance]", "[market].[FundCategoryAssignments]"
    ];

    private static readonly string[] Collections = ["price_series", "fund_details", "source_funds", "shariah_reports", "lessons", "stock_events"];

    public async Task RunAsync(TextWriter output, CancellationToken cancellationToken = default)
    {
        options.EnsureSafe();
        await using var from = new SqlConnection(PublishOptions.LocalSql);
        await from.OpenAsync(cancellationToken);
        await using var context = new MeezanDbContext(new DbContextOptionsBuilder<MeezanDbContext>().UseMeezanSqlServer(options.Target.Sql).Options);
        var fromMongo = new MongoClient(PublishOptions.LocalMongo).GetDatabase(PublishOptions.LocalMongoDatabase);
        var mongo = new MeezanMongoContext(new MongoClient(options.Target.Mongo), options.Target.MongoDatabase);
        var toMongo = new MongoClient(options.Target.Mongo).GetDatabase(options.Target.MongoDatabase);
        await toMongo.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: cancellationToken);
        if (!await context.Database.CanConnectAsync(cancellationToken)) throw new InvalidOperationException("The SQL database does not answer.");

        var waiting = (await context.Database.GetPendingMigrationsAsync(cancellationToken)).Count();
        output.WriteLine($"Both databases answer. Migrations to apply: {waiting}.");
        if (options.Fund is { } code)
        {
            await new FundPublisher(from, options.Target.Sql, fromMongo, toMongo).RunAsync(code, options.Write, output, cancellationToken);
            return;
        }

        if (options.FundPrices)
        {
            await new FundPricePublisher(context, options.Target.Sql, mongo).RunAsync(options.Write, output, cancellationToken);
            return;
        }

        if (options.Indices)
        {
            await new IndexPublisher(new MeezanMongoContext(new MongoClient(PublishOptions.LocalMongo), PublishOptions.LocalMongoDatabase), mongo).RunAsync(options.Write, output, cancellationToken);
            return;
        }

        if (!options.Write)
        {
            foreach (var table in Tables) output.WriteLine($"  {table}: {await CountAsync(from, null, table, cancellationToken)}");
            foreach (var name in Collections) output.WriteLine($"  {name}: {await fromMongo.GetCollection<BsonDocument>(name).EstimatedDocumentCountAsync(cancellationToken: cancellationToken)}");
            output.WriteLine("Nothing was written.");
            return;
        }

        await context.Database.MigrateAsync(cancellationToken);
        await mongo.EnsureIndexesAsync(cancellationToken);
        await using var to = new SqlConnection(options.Target.Sql);
        await to.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await to.BeginTransactionAsync(cancellationToken);
        foreach (var table in Tables)
        {
            if (await CountAsync(to, transaction, table, cancellationToken) == 0) continue;
            output.WriteLine($"{table} already has rows, so only the schema was brought up to date.");
            return;
        }

        foreach (var table in Tables) await CopyAsync(from, to, transaction, table, output, cancellationToken);
        foreach (var name in Collections) await CopyAsync(fromMongo.GetCollection<BsonDocument>(name), toMongo.GetCollection<BsonDocument>(name), output, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        output.WriteLine("Done.");
    }

    private static async Task CopyAsync(SqlConnection from, SqlConnection to, SqlTransaction transaction, string table, TextWriter output, CancellationToken cancellationToken)
    {
        await using var read = new SqlCommand($"SELECT * FROM {table}", from);
        await using var rows = await read.ExecuteReaderAsync(cancellationToken);
        using var copy = new SqlBulkCopy(to, SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.KeepNulls | SqlBulkCopyOptions.CheckConstraints, transaction) { DestinationTableName = table, BulkCopyTimeout = 300 };
        foreach (var column in await WritableColumnsAsync(to, transaction, table, cancellationToken)) copy.ColumnMappings.Add(column, column);
        await copy.WriteToServerAsync(rows, cancellationToken);
        output.WriteLine($"  {table}: {copy.RowsCopied}");
    }

    /// <summary>Row versions and computed columns are made by the server itself.</summary>
    private static async Task<List<string>> WritableColumnsAsync(SqlConnection to, SqlTransaction transaction, string table, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand("SELECT name FROM sys.columns WHERE object_id = OBJECT_ID(@table) AND is_computed = 0 AND system_type_id <> 189 AND generated_always_type = 0", to, transaction);
        command.Parameters.AddWithValue("@table", table);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        List<string> names = [];
        while (await reader.ReadAsync(cancellationToken)) names.Add(reader.GetString(0));
        return names;
    }

    private static async Task CopyAsync(IMongoCollection<BsonDocument> from, IMongoCollection<BsonDocument> to, TextWriter output, CancellationToken cancellationToken)
    {
        var count = 0;
        using var cursor = await from.Find(FilterDefinition<BsonDocument>.Empty, new FindOptions { BatchSize = 200 }).ToCursorAsync(cancellationToken);
        while (await cursor.MoveNextAsync(cancellationToken))
        {
            // Replacing by id lets a copy that broke in the middle run again.
            var writes = cursor.Current.Select(x => new ReplaceOneModel<BsonDocument>(Builders<BsonDocument>.Filter.Eq("_id", x["_id"]), x) { IsUpsert = true }).ToList();
            if (writes.Count == 0) continue;
            await to.BulkWriteAsync(writes, new BulkWriteOptions { IsOrdered = false }, cancellationToken);
            count += writes.Count;
        }

        output.WriteLine($"  {from.CollectionNamespace.CollectionName}: {count}");
    }

    private static async Task<int> CountAsync(SqlConnection connection, SqlTransaction? transaction, string table, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand($"SELECT COUNT(*) FROM {table}", connection, transaction);
        return (int)(await command.ExecuteScalarAsync(cancellationToken))!;
    }
}
