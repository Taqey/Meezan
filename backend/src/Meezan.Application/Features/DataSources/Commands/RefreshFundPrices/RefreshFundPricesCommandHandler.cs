using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;

public sealed class RefreshFundPricesCommandHandler(IUnitOfWork work, IFundSource source, IFoundFunds known, IPriceGaps gaps, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshFundPricesCommand, ApiResponse<SyncResultDto>>
{
    /// <summary>After this many pages in a row without a price the site is down or was rebuilt, so the rest is not asked.</summary>
    private const int MostFailures = 5;

    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshFundPricesCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.FundPrices, time.UtcNow());
        var funds = await work.Funds.GetManyWithNumbersAsync(request.Codes, cancellationToken);
        if (funds.Count == 0) return ApiResponse<SyncResultDto>.NotFound(Messages.FundUnknown);

        var pages = (await known.GetAsync(cancellationToken)).Where(x => x.State == FoundFundState.Ours).ToLookup(x => x.OurCode, x => x.Page, StringComparer.OrdinalIgnoreCase);
        var (answered, failures) = (0, 0);
        try
        {
            foreach (var fund in funds)
            {
                if (pages[fund.Code].FirstOrDefault() is not { } page)
                {
                    tally.Skip($"{fund.Code}: we do not know its page at the source.");
                    continue;
                }

                if (await source.GetAsync(page, cancellationToken) is not { } from)
                {
                    tally.Skip($"{fund.Code}: its page gave nothing.");
                    if (++failures < MostFailures) continue;
                    tally.Note($"REVIEW: {MostFailures} pages in a row gave nothing, so the rest was not asked.");
                    break;
                }

                (answered, failures) = (answered + 1, 0);
                if (!from.Code.Equals(fund.Code, StringComparison.OrdinalIgnoreCase))
                {
                    tally.Skip($"{fund.Code}: REVIEW, its page is now of {from.Code}.");
                    continue;
                }

                if (await FundUpdate.NewDayAsync(fund, from, time.CairoToday(), gaps, tally.Note, tally.Skip, cancellationToken) is not { } day) continue;
                work.Enqueue(new PricesRecorded(PriceSeriesKind.Fund, fund.Code, [day]));
                tally.Updated.Add(fund.Code);
                await work.SaveChangesAsync(cancellationToken);
            }
        }
        catch (SourceRefusedException refusal)
        {
            (answered, failures) = (0, MostFailures);
            tally.Note($"REVIEW: {refusal.Message} The rest was not asked.");
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.FundPrices, null, tally.ToResult(), FundTags.For(tally.Updated));
        var succeeded = answered > 0 && failures < MostFailures;
        work.Enqueue(tally.ToRun(time.UtcNow(), succeeded));
        await work.SaveChangesAsync(cancellationToken);
        return succeeded ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
