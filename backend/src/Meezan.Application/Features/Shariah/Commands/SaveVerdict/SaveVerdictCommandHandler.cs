using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Shariah.Common.Helpers;

namespace Meezan.Application.Features.Shariah.Commands.SaveVerdict;

public sealed class SaveVerdictCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<SaveVerdictCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(SaveVerdictCommand request, CancellationToken cancellationToken)
    {
        if (await work.Stocks.FindIdAsync(request.Ticker, cancellationToken) is not { } stockId) return ApiResponse.NotFound(AdminMessages.StockUnknown);

        var now = time.UtcNow();
        var verdict = await work.Shariah.GetVerdictAsync(stockId, cancellationToken);
        var before = verdict?.ToAudit();
        if (verdict is null) work.Shariah.Add(verdict = VerdictMapping.New(stockId, now));
        var stateBefore = verdict.State;
        request.Body.Apply(verdict, now);
        VerdictRevision.Revise(verdict, await work.Shariah.GetOpinionsAsync(stockId, cancellationToken), now, keepsState: request.Body.State is not null);

        if (verdict.State != stateBefore) await VerdictAlerts.StampAsync(work, [stockId], now, cancellationToken);
        work.Enqueue(VerdictRevision.ToReport(request.Ticker, verdict, time.CairoToday()));
        work.RecordChange(user, now, AuditEntities.ShariahVerdict, request.Ticker, before, verdict.ToAudit(), MarketTags.ForShariah([request.Ticker]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
