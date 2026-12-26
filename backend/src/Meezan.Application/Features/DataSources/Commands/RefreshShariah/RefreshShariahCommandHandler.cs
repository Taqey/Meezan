using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.Shariah.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.RefreshShariah;

public sealed class RefreshShariahCommandHandler(IUnitOfWork work, IShariahSource feed, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshShariahCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshShariahCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.Shariah, time.UtcNow());
        var items = await feed.GetAsync(cancellationToken);
        var now = time.UtcNow();
        var book = await ShariahBook.OpenAsync(work, now, cancellationToken);
        foreach (var item in items)
        {
            if (book.Find(item.Ticker) is not { } stock)
            {
                tally.Skip($"{item.Ticker}: we do not have this stock.");
                continue;
            }

            if (ShariahUpdate.ExclusionReason(book, stock) is { } reason)
            {
                tally.Skip($"{stock.Ticker}: {reason}");
                continue;
            }

            ShariahUpdate.Apply(book, stock, item, now);
            work.Enqueue(VerdictRevision.ToReport(stock.Ticker, book.Verdict(stock), time.CairoToday()));
            tally.Updated.Add(stock.Ticker);
        }

        await VerdictAlerts.StampAsync(work, book.WithNewState, now, cancellationToken);
        if (tally.Updated.Count > 0) work.RecordChange(user, now, AuditEntities.Sync, SyncNames.Shariah, null, tally.ToResult(), MarketTags.ForShariah(tally.Updated));
        work.Enqueue(tally.ToRun(time.UtcNow()));
        await work.SaveChangesAsync(cancellationToken);
        return tally.Updated.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
