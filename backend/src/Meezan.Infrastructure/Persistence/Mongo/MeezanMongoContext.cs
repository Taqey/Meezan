using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Mongo;

/// <summary>The only door to MongoDB for the new API. One client for the whole process.</summary>
public sealed class MeezanMongoContext
{
    static MeezanMongoContext() => ConventionRegistry.Register(
        "meezan-v1",
        new ConventionPack { new CamelCaseElementNameConvention(), new IgnoreIfNullConvention(true), new IgnoreExtraElementsConvention(true) },
        type => type.Namespace == typeof(PriceSeriesDocument).Namespace);

    public MeezanMongoContext(IMongoClient client, string database) => Database = client.GetDatabase(database);

    public IMongoDatabase Database { get; }
    public IMongoCollection<PriceSeriesDocument> PriceSeries => Database.GetCollection<PriceSeriesDocument>("price_series");
    public IMongoCollection<StockEventDocument> StockEvents => Database.GetCollection<StockEventDocument>("stock_events");
    public IMongoCollection<FundDetailsDocument> FundDetails => Database.GetCollection<FundDetailsDocument>("fund_details");
    public IMongoCollection<SourceFundDocument> SourceFunds => Database.GetCollection<SourceFundDocument>("source_funds");
    public IMongoCollection<ShariahReportDocument> ShariahReports => Database.GetCollection<ShariahReportDocument>("shariah_reports");
    public IMongoCollection<LessonDocument> Lessons => Database.GetCollection<LessonDocument>("lessons");
    public IMongoCollection<SyncRunDocument> SyncRuns => Database.GetCollection<SyncRunDocument>("sync_runs");
    public IMongoCollection<RawImportDocument> RawImports => Database.GetCollection<RawImportDocument>("raw_imports");
    public IMongoCollection<AuditLogDocument> AuditLogs => Database.GetCollection<AuditLogDocument>("audit_logs");
    public IMongoCollection<FinancialStatementDocument> FinancialStatements => Database.GetCollection<FinancialStatementDocument>("financial_statements");

    /// <summary>Safe to run on every start. Fund details, funds of the source and lessons are found by _id, which is always unique.</summary>
    public async Task EnsureIndexesAsync(CancellationToken cancellationToken = default)
    {
        await PriceSeries.Indexes.CreateOneAsync(new CreateIndexModel<PriceSeriesDocument>(
            Builders<PriceSeriesDocument>.IndexKeys.Ascending(x => x.Kind).Ascending(x => x.Code).Ascending(x => x.Year),
            new CreateIndexOptions { Unique = true }), cancellationToken: cancellationToken);
        await StockEvents.Indexes.CreateOneAsync(new CreateIndexModel<StockEventDocument>(
            Builders<StockEventDocument>.IndexKeys.Ascending(x => x.Ticker).Descending(x => x.Day)), cancellationToken: cancellationToken);
        await ShariahReports.Indexes.CreateOneAsync(new CreateIndexModel<ShariahReportDocument>(
            Builders<ShariahReportDocument>.IndexKeys.Ascending(x => x.Ticker).Descending(x => x.On)), cancellationToken: cancellationToken);
        await Lessons.Indexes.CreateOneAsync(new CreateIndexModel<LessonDocument>(
            Builders<LessonDocument>.IndexKeys.Ascending(x => x.Track).Ascending(x => x.SortOrder)), cancellationToken: cancellationToken);
        await SyncRuns.Indexes.CreateOneAsync(new CreateIndexModel<SyncRunDocument>(
            Builders<SyncRunDocument>.IndexKeys.Ascending(x => x.StartedAt),
            new CreateIndexOptions { ExpireAfter = TimeSpan.FromDays(90) }), cancellationToken: cancellationToken);
        await RawImports.Indexes.CreateOneAsync(new CreateIndexModel<RawImportDocument>(
            Builders<RawImportDocument>.IndexKeys.Ascending(x => x.FetchedAt),
            new CreateIndexOptions { ExpireAfter = TimeSpan.FromDays(30) }), cancellationToken: cancellationToken);
        await AuditLogs.Indexes.CreateOneAsync(new CreateIndexModel<AuditLogDocument>(
            Builders<AuditLogDocument>.IndexKeys.Ascending(x => x.Entity).Ascending(x => x.EntityId).Descending(x => x.ChangedAt)), cancellationToken: cancellationToken);
        await FinancialStatements.Indexes.CreateOneAsync(new CreateIndexModel<FinancialStatementDocument>(
            Builders<FinancialStatementDocument>.IndexKeys.Ascending(x => x.Ticker).Descending(x => x.Year).Ascending(x => x.Quarter).Ascending(x => x.StatementType)), cancellationToken: cancellationToken);
    }
}
