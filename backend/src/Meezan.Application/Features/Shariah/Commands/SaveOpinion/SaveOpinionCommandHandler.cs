using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Shariah.Common.Helpers;
using Meezan.Domain.Entities.Shariah;

namespace Meezan.Application.Features.Shariah.Commands.SaveOpinion;

public sealed class SaveOpinionCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<SaveOpinionCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(SaveOpinionCommand request, CancellationToken cancellationToken)
    {
        if (await work.Stocks.FindIdAsync(request.Ticker, cancellationToken) is not { } stockId) return ApiResponse.NotFound(AdminMessages.StockUnknown);

        var (body, now) = (request.Body, time.UtcNow());
        var opinions = (await work.Shariah.GetOpinionsAsync(stockId, cancellationToken)).ToList();
        var opinion = opinions.Find(x => x.Source == request.Source);
        var before = opinion is null ? null : new { opinion.State, opinion.Percentage, opinion.Note };
        if (opinion is null)
        {
            opinions.Add(opinion = new ShariahOpinion { StockId = stockId, Source = request.Source });
            work.Shariah.Add(opinion);
        }

        (opinion.State, opinion.Percentage, opinion.Note) = (body.State, body.Percentage, body.Note?.Trim());
        (opinion.SourceUpdatedOn, opinion.FetchedAt) = (time.CairoToday(), now);
        var verdict = await work.Shariah.GetVerdictAsync(stockId, cancellationToken);
        if (verdict is null) work.Shariah.Add(verdict = VerdictMapping.New(stockId, now));
        var stateBefore = verdict.State;
        VerdictRevision.Revise(verdict, opinions, now, keepsState: verdict.IsManual);

        if (verdict.State != stateBefore) await VerdictAlerts.StampAsync(work, [stockId], now, cancellationToken);
        work.RecordChange(user, now, AuditEntities.ShariahOpinion, $"{request.Ticker}:{request.Source}", before, body, MarketTags.ForShariah([request.Ticker]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
