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

namespace Meezan.Application.Features.DataSources.Commands.FillFundHistory;

public sealed class FillFundHistoryCommandHandler(IUnitOfWork work, IFundSource source, IPriceGaps gaps, ICurrentUser user, TimeProvider time) : IRequestHandler<FillFundHistoryCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(FillFundHistoryCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.FundHistory, time.UtcNow());
        var funds = await work.Funds.GetManyWithNumbersAsync(request.Codes, cancellationToken);
        if (funds.Count == 0) return ApiResponse<SyncResultDto>.NotFound(Messages.FundUnknown);

        var found = (await source.GetFundsAsync(cancellationToken)).ToDictionary(f => f.Code, StringComparer.OrdinalIgnoreCase);
        foreach (var fund in funds)
        {
            if (!found.TryGetValue(fund.Code, out var from))
            {
                tally.Skip($"{fund.Code}: not at the source.");
                continue;
            }

            var points = FundHistory.Clean(await source.GetHistoryAsync(from.Id, onlyRecent: false, cancellationToken), time.CairoToday(), fund.Performance?.Price ?? from.Price, from.Kind, text => tally.Note($"{fund.Code}: {text}"));
            var result = await gaps.CompareAsync(fund.Code, points, cancellationToken);
            if (result.Different.Count > 0) tally.Note($"{fund.Code}: {result.Different.Count} days differ from the source{(request.Overwrite ? " and were replaced" : "")}.");
            List<PricePoint> days = [.. result.Missing, .. request.Overwrite ? result.Different : []];
            if (days.Count == 0) continue;
            work.Enqueue(new PricesRecorded(PriceSeriesKind.Fund, fund.Code, days));
            tally.Updated.Add(fund.Code);
            await work.SaveChangesAsync(cancellationToken);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.FundHistory, null, tally.ToResult(), FundTags.For(tally.Updated));
        work.Enqueue(tally.ToRun(time.UtcNow(), found.Count > 0));
        await work.SaveChangesAsync(cancellationToken);
        return found.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
