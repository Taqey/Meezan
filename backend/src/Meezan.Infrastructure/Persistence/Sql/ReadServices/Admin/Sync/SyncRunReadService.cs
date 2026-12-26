using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Queries.GetSyncRuns;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Sync;

internal sealed class SyncRunReadService(MeezanMongoContext mongo) : ISyncRunReadService
{
    private const int NotesShown = 50;

    public async Task<PageDto<SyncRunDto>> GetAsync(
        string? source,
        string? status = null,
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var builder = Builders<SyncRunDocument>.Filter;
        var filters = new List<FilterDefinition<SyncRunDocument>>();

        if (!string.IsNullOrWhiteSpace(source))
            filters.Add(builder.Eq(x => x.Source, source.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
        {
            switch (status.Trim().ToLowerInvariant())
            {
                case "succeeded":
                    filters.Add(builder.Eq(x => x.Succeeded, true));
                    break;
                case "failed":
                    filters.Add(builder.Eq(x => x.Succeeded, false));
                    break;
                case "partial":
                    filters.Add(builder.And(
                        builder.Eq(x => x.Succeeded, true),
                        builder.Or(
                            builder.Gt("counts.skipped", 0),
                            builder.Ne("rejected.0", BsonNull.Value))));
                    break;
            }
        }

        if (from.HasValue)
            filters.Add(builder.Gte(x => x.StartedAt, from.Value));

        if (to.HasValue)
            filters.Add(builder.Lte(x => x.StartedAt, to.Value));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var regex = new BsonRegularExpression(Regex.Escape(search.Trim()), "i");
            filters.Add(builder.Or(
                builder.Regex(x => x.Source, regex),
                builder.Regex("rejected", regex)));
        }

        var filter = filters.Count == 0 ? builder.Empty : builder.And(filters);
        var total = await mongo.SyncRuns.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var rows = await mongo.SyncRuns.Find(filter).SortByDescending(x => x.StartedAt).Skip((page - 1) * pageSize).Limit(pageSize)
            .Project<SyncRunDocument>(Builders<SyncRunDocument>.Projection.Slice(x => x.Rejected, NotesShown)).ToListAsync(cancellationToken);
        return new([.. rows.Select(ToDto)], page, pageSize, (int)total);
    }

    private static SyncRunDto ToDto(SyncRunDocument run) => new(
        run.Source,
        run.StartedAt,
        run.FinishedAt,
        run.Succeeded,
        run.Counts.GetValueOrDefault(SyncRunDocument.Updated),
        run.Counts.GetValueOrDefault(SyncRunDocument.Skipped),
        run.Rejected,
        (long)Math.Max(0, (run.FinishedAt - run.StartedAt).TotalMilliseconds));
}
