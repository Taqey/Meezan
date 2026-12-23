using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Shariah.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Shariah.Commands.ReleaseVerdict;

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
