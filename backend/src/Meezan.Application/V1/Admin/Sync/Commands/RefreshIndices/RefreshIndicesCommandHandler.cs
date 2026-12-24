using MediatR;
using Meezan.Application.Common.Interfaces.Caching.V1;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Sync.Helpers;
using Meezan.Application.V1.Admin.Sync.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshIndices;

public sealed class RefreshIndicesCommandHandler(IUnitOfWork work, IIndexValueSource source, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshIndicesCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshIndicesCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.Indices, time.UtcNow());
        var indices = await work.Indices.GetAllAsync(cancellationToken);
        var values = (await source.GetAsync([.. indices.Select(x => x.Code)], cancellationToken)).ToDictionary(x => x.Code);
        foreach (var index in indices)
        {
            if (!values.TryGetValue(index.Code, out var value))
            {
                tally.Skip($"{index.Code}: no value at the source.");
                continue;
            }

            (index.Value, index.ChangePct, index.AsOf, index.Source) = (value.Value, value.ChangePct, time.UtcNow(), value.Source);
            work.Enqueue(new PricesRecorded(PriceSeriesKind.Index, index.Code, [new(time.CairoToday(), value.Value)]));
            tally.Updated.Add(index.Code);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.Indices, null, tally.ToResult(), CacheTags.Indices);
        work.Enqueue(tally.ToRun(time.UtcNow()));
        await work.SaveChangesAsync(cancellationToken);
        return tally.Updated.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
