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

public sealed class RefreshFundPricesCommandHandler(IUnitOfWork work, IFundSource source, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshFundPricesCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshFundPricesCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.FundPrices, time.UtcNow());
        var funds = await work.Funds.GetManyWithNumbersAsync(request.Codes, cancellationToken);
        if (funds.Count == 0) return ApiResponse<SyncResultDto>.NotFound(Messages.FundUnknown);

        var found = (await source.GetFundsAsync(cancellationToken)).ToDictionary(f => f.Code, StringComparer.OrdinalIgnoreCase);
        var (today, now, isUsable) = (time.CairoToday(), time.UtcNow(), FundUpdate.IsUsable(funds, found));
        if (!isUsable) tally.Note("REVIEW: the answer was broken, so nothing was written.");
        foreach (var fund in isUsable ? funds : [])
        {
            if (!found.TryGetValue(fund.Code, out var from)) tally.Skip($"{fund.Code}: not at the source.");
            else if (FundUpdate.ApplyPrice(fund, from, today, now) is { } note) tally.Skip(note);
            else
            {
                work.Enqueue(new PricesRecorded(PriceSeriesKind.Fund, fund.Code, [new(fund.Performance!.PriceOn, fund.Performance.Price)]));
                tally.Updated.Add(fund.Code);
            }
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, now, AuditEntities.Sync, SyncNames.FundPrices, null, tally.ToResult(), FundTags.For(tally.Updated));
        work.Enqueue(tally.ToRun(time.UtcNow()));
        await work.SaveChangesAsync(cancellationToken);
        return tally.Updated.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
