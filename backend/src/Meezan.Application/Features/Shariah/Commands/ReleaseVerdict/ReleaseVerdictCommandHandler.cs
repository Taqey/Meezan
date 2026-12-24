using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Shariah.Common.Helpers;

namespace Meezan.Application.Features.Shariah.Commands.ReleaseVerdict;

public sealed class ReleaseVerdictCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<ReleaseVerdictCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(ReleaseVerdictCommand request, CancellationToken cancellationToken)
    {
        if (await work.Stocks.FindIdAsync(request.Ticker, cancellationToken) is not { } stockId || await work.Shariah.GetVerdictAsync(stockId, cancellationToken) is not { } verdict) return ApiResponse.NotFound(AdminMessages.StockUnknown);

        var (before, now) = (verdict.ToAudit(), time.UtcNow());
        var stateBefore = verdict.State;
        verdict.IsManual = false;
        VerdictRevision.Revise(verdict, await work.Shariah.GetOpinionsAsync(stockId, cancellationToken), now);
        if (verdict.State != stateBefore) await VerdictAlerts.StampAsync(work, [stockId], now, cancellationToken);
        work.RecordChange(user, now, AuditEntities.ShariahVerdict, request.Ticker, before, verdict.ToAudit(), MarketTags.ForShariah([request.Ticker]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Undone);
    }
}
