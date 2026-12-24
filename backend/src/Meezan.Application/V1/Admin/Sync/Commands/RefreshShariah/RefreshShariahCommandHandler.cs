using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Shariah.Helpers;
using Meezan.Application.V1.Admin.Sync.Helpers;
using Meezan.Application.V1.Admin.Sync.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshShariah;

public sealed class RefreshShariahCommandHandler(IUnitOfWork work, IShariahFeed feed, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshShariahCommand, ApiResponse<SyncResultDto>>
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
