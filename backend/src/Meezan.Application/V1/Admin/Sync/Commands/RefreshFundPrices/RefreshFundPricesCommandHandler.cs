using MediatR;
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

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshFundPrices;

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
