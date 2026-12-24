using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.Indices.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.RefreshIndices;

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

            var at = IndexFreshness.TimeOf(value.Value, value.TradedAt, index.Value, index.AsOf, time.UtcNow());
            if (CairoTime.DayOf(at) < time.CairoToday()) tally.Note($"{index.Code}: the source still serves the value of {CairoTime.DayOf(at):yyyy-MM-dd}.");
            (index.Value, index.ChangePct, index.AsOf, index.Source) = (value.Value, value.ChangePct, at, value.Source);
            work.Enqueue(new PricesRecorded(PriceSeriesKind.Index, index.Code, [new(CairoTime.DayOf(at), value.Value)]));
            tally.Updated.Add(index.Code);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.Indices, null, tally.ToResult(), CacheTags.Indices);
        work.Enqueue(tally.ToRun(time.UtcNow()));
        await work.SaveChangesAsync(cancellationToken);
        return tally.Updated.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
