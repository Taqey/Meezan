using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.Json;

namespace Meezan.Infrastructure.Persistence.Mongo;

public sealed class PriceSeriesStore(MeezanMongoContext mongo) : IPriceSeriesReadService, IPriceSeriesWriter
{
    public async Task<IReadOnlyList<PricePoint>> ReadAsync(PriceSeriesKind kind, string code, DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
    {
        if (to < from) return [];
        var (kindName, codeName) = (Name(kind), code.ToUpperInvariant());
        var years = await mongo.PriceSeries
            .Find(x => x.Kind == kindName && x.Code == codeName && x.Year >= from.Year && x.Year <= to.Year)
            .SortBy(x => x.Year)
            .Project(x => new { x.Year, x.Days })
            .ToListAsync(cancellationToken);

        return [.. years.SelectMany(year => year.Days.Select(day => ToPoint(year.Year, day))).Where(point => point.Day >= from && point.Day <= to)];
    }

    public async Task<PriceSeriesSpan?> GetSpanAsync(PriceSeriesKind kind, string code, CancellationToken cancellationToken = default)
    {
        var (kindName, codeName) = (Name(kind), code.ToUpperInvariant());
        var projection = Builders<PriceSeriesDocument>.Projection;
        var first = await mongo.PriceSeries.Find(x => x.Kind == kindName && x.Code == codeName)
            .SortBy(x => x.Year).Project<PriceSeriesDocument>(projection.Slice(x => x.Days, 1)).FirstOrDefaultAsync(cancellationToken);
        if (first is null) return null;
        // Two years, because the last price may be the first of its year.
        var latest = await mongo.PriceSeries.Find(x => x.Kind == kindName && x.Code == codeName)
            .SortByDescending(x => x.Year).Limit(2).Project<PriceSeriesDocument>(projection.Slice(x => x.Days, -2)).ToListAsync(cancellationToken);
        var days = latest.SelectMany(year => year.Days.Select(day => ToPoint(year.Year, day).Day)).OrderDescending().ToList();
        return new PriceSeriesSpan(ToPoint(first.Year, first.Days[0]).Day, days.Count > 1 ? days[1] : days[0], days[0]);
    }

    public async Task UpsertAsync(PriceSeriesKind kind, string code, IReadOnlyCollection<PricePoint> points, CancellationToken cancellationToken = default)
    {
        if (points.Count == 0) return;
        if (points.Any(x => x.Price <= 0)) throw new ArgumentException("Prices are above zero.", nameof(points));
        var updates = points.GroupBy(x => x.Day.Year).Select(year => MergeYear(Name(kind), code.ToUpperInvariant(), year.Key, year)).ToList();
        try
        {
            await mongo.PriceSeries.BulkWriteAsync(updates, cancellationToken: cancellationToken);
        }
        catch (MongoBulkWriteException exception) when (exception.WriteErrors.All(x => x.Category == ServerErrorCategory.DuplicateKey))
        {
            // Two writers created the same new year at once. The document exists now, so the same merge updates it.
            await mongo.PriceSeries.BulkWriteAsync(updates, cancellationToken: cancellationToken);
        }
    }

    public async Task ReplaceAsync(PriceSeriesKind kind, string code, IReadOnlyCollection<PricePoint> points, CancellationToken cancellationToken = default)
    {
        if (points.Count == 0 || points.Any(x => x.Price <= 0)) throw new ArgumentException("A history needs days, and prices above zero.", nameof(points));
        var (kindName, codeName) = (Name(kind), code.ToUpperInvariant());
        var years = points.GroupBy(x => x.Day.Year).Select(year => new PriceSeriesDocument
        {
            Id = $"{kindName}:{codeName}:{year.Key}",
            Kind = kindName,
            Code = codeName,
            Year = year.Key,
            Days = [.. year.GroupBy(x => x.Day.DayOfYear).OrderBy(x => x.Key).Select(x => new PriceDay { D = x.Key, V = (double)x.Last().Price })]
        }).ToList();
        var kept = years.ConvertAll(x => x.Id);
        List<WriteModel<PriceSeriesDocument>> writes =
        [
            .. years.Select(x => new ReplaceOneModel<PriceSeriesDocument>(Builders<PriceSeriesDocument>.Filter.Eq(y => y.Id, x.Id), x) { IsUpsert = true }),
            new DeleteManyModel<PriceSeriesDocument>(Builders<PriceSeriesDocument>.Filter.Where(x => x.Kind == kindName && x.Code == codeName && !kept.Contains(x.Id)))
        ];
        await mongo.PriceSeries.BulkWriteAsync(writes, cancellationToken: cancellationToken);
    }

    /// <summary>One atomic update: drop the days being replaced, add the new ones, keep the list in order.</summary>
    private static UpdateOneModel<PriceSeriesDocument> MergeYear(string kind, string code, int year, IEnumerable<PricePoint> points)
    {
        var days = points.GroupBy(x => x.Day.DayOfYear).ToDictionary(x => x.Key, x => (double)x.Last().Price);
        var replaced = new BsonArray(days.Keys);
        var added = new BsonArray(days.Select(x => new BsonDocument { { "d", x.Key }, { "v", x.Value } }));
        var kept = new BsonDocument("$filter", new BsonDocument
        {
            { "input", new BsonDocument("$ifNull", new BsonArray { "$days", new BsonArray() }) },
            { "cond", new BsonDocument("$not", new BsonArray { new BsonDocument("$in", new BsonArray { "$$this.d", replaced }) }) }
        });
        var merged = new BsonDocument("$sortArray", new BsonDocument
        {
            { "input", new BsonDocument("$concatArrays", new BsonArray { kept, added }) },
            { "sortBy", new BsonDocument("d", 1) }
        });
        var set = new BsonDocument("$set", new BsonDocument { { "kind", kind }, { "code", code }, { "year", year }, { "days", merged } });
        var id = $"{kind}:{code}:{year}";
        PipelineDefinition<PriceSeriesDocument, PriceSeriesDocument> pipeline = new[] { set };
        return new UpdateOneModel<PriceSeriesDocument>(Builders<PriceSeriesDocument>.Filter.Eq(x => x.Id, id), Builders<PriceSeriesDocument>.Update.Pipeline(pipeline)) { IsUpsert = true };
    }

    private static PricePoint ToPoint(int year, PriceDay day) => new(new DateOnly(year, 1, 1).AddDays(day.D - 1), (decimal)day.V);

    private static string Name(PriceSeriesKind kind) => JsonNamingPolicy.CamelCase.ConvertName(kind.ToString());
}
