using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;

public sealed class RefreshFundPricesCommandHandler(IUnitOfWork work, IFundSource source, IPriceGaps gaps, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshFundPricesCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshFundPricesCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.FundPrices, time.UtcNow());
        var funds = await work.Funds.GetManyWithNumbersAsync(request.Codes, cancellationToken);
        if (funds.Count == 0) return ApiResponse<SyncResultDto>.NotFound(Messages.FundUnknown);

        var found = (await source.GetFundsAsync(cancellationToken)).ToDictionary(f => f.Code, StringComparer.OrdinalIgnoreCase);
        var isUsable = FundUpdate.IsUsable(funds, found);
        if (!isUsable) tally.Note("REVIEW: the answer was broken, so nothing was written.");
        foreach (var fund in isUsable ? funds : [])
        {
            if (!found.TryGetValue(fund.Code, out var from))
            {
                tally.Skip($"{fund.Code}: not at the source.");
                continue;
            }

            var points = FundHistory.Clean(await source.GetHistoryAsync(from.Id, onlyRecent: true, cancellationToken), time.CairoToday(), fund.Performance?.Price ?? from.Price, from.Kind, note => tally.Note($"{fund.Code}: {note}"));
            var days = await FundUpdate.NewDaysAsync(fund, points, gaps, tally.Skip, cancellationToken);
            if (days.Count == 0) continue;
            if (fund.Performance is not null) FundUpdate.ApplyProviderReturns(fund.Performance, from);
            work.Enqueue(new PricesRecorded(PriceSeriesKind.Fund, fund.Code, days));
            tally.Updated.Add(fund.Code);
            await work.SaveChangesAsync(cancellationToken);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.FundPrices, null, tally.ToResult(), FundTags.For(tally.Updated));
        work.Enqueue(tally.ToRun(time.UtcNow(), isUsable));
        await work.SaveChangesAsync(cancellationToken);
        return isUsable ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
