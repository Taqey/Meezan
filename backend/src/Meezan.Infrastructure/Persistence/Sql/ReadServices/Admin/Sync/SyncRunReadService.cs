using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Queries.GetSyncRuns;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Sync;

internal sealed class SyncRunReadService(MeezanMongoContext mongo) : ISyncRunReadService
{
    private const int NotesShown = 50;

    public async Task<PageDto<SyncRunDto>> GetAsync(string? source, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var filter = source is null ? Builders<SyncRunDocument>.Filter.Empty : Builders<SyncRunDocument>.Filter.Eq(x => x.Source, source);
        var total = await mongo.SyncRuns.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var rows = await mongo.SyncRuns.Find(filter).SortByDescending(x => x.StartedAt).Skip((page - 1) * pageSize).Limit(pageSize)
            .Project<SyncRunDocument>(Builders<SyncRunDocument>.Projection.Slice(x => x.Rejected, NotesShown)).ToListAsync(cancellationToken);
        return new([.. rows.Select(ToDto)], page, pageSize, (int)total);
    }

    private static SyncRunDto ToDto(SyncRunDocument run) => new(
        run.Source, run.StartedAt, run.FinishedAt, run.Succeeded, run.Counts.GetValueOrDefault(SyncRunDocument.Updated), run.Counts.GetValueOrDefault(SyncRunDocument.Skipped), run.Rejected);
}
