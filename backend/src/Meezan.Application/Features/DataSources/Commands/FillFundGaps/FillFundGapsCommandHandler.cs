using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.FillFundGaps;

public sealed class FillFundGapsCommandHandler(
    IUnitOfWork work,
    IFundSource source,
    IFoundFunds known,
    IPriceSeriesReadService prices,
    IPriceGaps gaps,
    ICurrentUser user,
    TimeProvider time) : IRequestHandler<FillFundGapsCommand, ApiResponse<SyncResultDto>>
{
    private const int MostFailures = 5;

    public async Task<ApiResponse<SyncResultDto>> Handle(FillFundGapsCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.FundGaps, time.UtcNow());
        var funds = await work.Funds.GetManyWithNumbersAsync(request.Codes, cancellationToken);
        if (funds.Count == 0) return ApiResponse<SyncResultDto>.NotFound(Messages.FundUnknown);

        var today = time.CairoToday();
        var pages = (await known.GetAsync(cancellationToken))
            .Where(x => x.State == FoundFundState.Ours)
            .ToLookup(x => x.OurCode, x => x.Page, StringComparer.OrdinalIgnoreCase);

        var (checkedCount, failures) = (0, 0);
        try
        {
            foreach (var fund in funds)
            {
                var analysis = await FundGapCheck.InspectAsync(fund, today, prices, gaps, cancellationToken);
                var toRecord = new List<PricePoint>();
                if (analysis.MissingFromPerformance is { } perfPoint) toRecord.Add(perfPoint);
                if (analysis.InternalGapCount > 0) tally.Note($"{fund.Code}: {analysis.InternalGapCount} historical NAV gap(s) detected.");

                if (analysis.NeedsSourceFetch)
                {
                    if (pages[fund.Code].FirstOrDefault() is not { } page)
                    {
                        tally.Skip($"{fund.Code}: we do not know its page at the source.");
                    }
                    else if (await source.GetAsync(page, cancellationToken) is not { } from)
                    {
                        tally.Skip($"{fund.Code}: its page gave nothing.");
                        if (++failures >= MostFailures)
                        {
                            tally.Note($"REVIEW: {MostFailures} pages in a row gave nothing, so the rest was not asked.");
                            break;
                        }
                    }
                    else
                    {
                        (checkedCount, failures) = (checkedCount + 1, 0);
                        if (!from.Code.Equals(fund.Code, StringComparison.OrdinalIgnoreCase))
                        {
                            tally.Skip($"{fund.Code}: REVIEW, its page is now of {from.Code}.");
                        }
                        else if (await FundUpdate.NewDayAsync(fund, from, today, gaps, tally.Note, tally.Skip, cancellationToken) is { } day
                            && !toRecord.Any(x => x.Day == day.Day))
                        {
                            toRecord.Add(day);
                        }
                    }
                }
                else
                {
                    checkedCount++;
                }

                if (toRecord.Count == 0) continue;
                work.Enqueue(new PricesRecorded(PriceSeriesKind.Fund, fund.Code, toRecord));
                tally.Updated.Add(fund.Code);
                await work.SaveChangesAsync(cancellationToken);
            }
        }
        catch (SourceRefusedException refusal)
        {
            (checkedCount, failures) = (0, MostFailures);
            tally.Note($"REVIEW: {refusal.Message} The rest was not asked.");
        }

        if (tally.Updated.Count > 0)
            work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.FundGaps, null, tally.ToResult(), FundTags.For(tally.Updated));

        var succeeded = (checkedCount > 0 || tally.Updated.Count > 0) && failures < MostFailures;
        work.Enqueue(tally.ToRun(time.UtcNow(), succeeded));
        await work.SaveChangesAsync(cancellationToken);
        return succeeded ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
