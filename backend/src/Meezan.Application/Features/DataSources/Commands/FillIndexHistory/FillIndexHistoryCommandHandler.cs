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
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Commands.FillIndexHistory;

public sealed class FillIndexHistoryCommandHandler(IUnitOfWork work, IIndexHistorySource source, IIndexPriceGaps gaps, ICurrentUser user, TimeProvider time) : IRequestHandler<FillIndexHistoryCommand, ApiResponse<SyncResultDto>>
{
    private const int Years = 7;

    public async Task<ApiResponse<SyncResultDto>> Handle(FillIndexHistoryCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.IndexHistory, time.UtcNow());
        var (today, stopped) = (time.CairoToday(), false);
        foreach (var index in await work.Indices.GetAllAsync(cancellationToken))
        {
            var answer = await source.GetAsync(index.Code, Years, cancellationToken);
            if (answer.Outcome != StockHistoryOutcome.Found) tally.Skip($"{index.Code}: {answer.Reason}");
            if (answer.Outcome == StockHistoryOutcome.Refused)
            {
                stopped = true;
                break;
            }

            if (answer.Outcome != StockHistoryOutcome.Found) continue;
            List<PricePoint> points = [.. answer.Points.Where(x => x.Day >= today.AddYears(-Years) && x.Day < today)];
            if (IndexHistory.Doubt(points, index.Value, index.AsOf is { } at ? CairoTime.DayOf(at) : null) is { } doubt)
            {
                tally.Skip($"{index.Code}: left out, {doubt}.");
                continue;
            }

            var result = await gaps.CompareAsync(index.Code, points, cancellationToken);
            if (result.Different.Count > 0) tally.Note($"{index.Code}: {result.Different.Count} days differ from the source, the last on {result.Different[^1].Day:yyyy-MM-dd}. They were replaced.");
            List<PricePoint> days = [.. result.Missing, .. result.Different];
            if (days.Count == 0) continue;
            work.Enqueue(new PricesRecorded(PriceSeriesKind.Index, index.Code, days));
            tally.Updated.Add(index.Code);
            await work.SaveChangesAsync(cancellationToken);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.IndexHistory, null, tally.ToResult(), CacheTags.Indices);
        work.Enqueue(tally.ToRun(time.UtcNow(), !stopped));
        await work.SaveChangesAsync(cancellationToken);
        return stopped ? ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown) : ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved);
    }
}
