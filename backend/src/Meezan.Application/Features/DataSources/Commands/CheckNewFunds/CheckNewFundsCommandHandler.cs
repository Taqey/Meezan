using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Commands.CheckNewFunds;

public sealed class CheckNewFundsCommandHandler(IUnitOfWork work, IFundSource source, IFoundFunds found, TimeProvider time) : IRequestHandler<CheckNewFundsCommand, ApiResponse<SyncResultDto>>
{
    /// <summary>The rest waits for the next night.</summary>
    private const int MostPages = 30;

    public async Task<ApiResponse<SyncResultDto>> Handle(CheckNewFundsCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.NewFunds, time.UtcNow());
        var remembered = await found.GetAsync(cancellationToken);
        var (pages, funds) = ((IReadOnlyList<string>)[], new List<SourceFund>());
        try
        {
            pages = await source.GetPagesAsync(cancellationToken);
            foreach (var page in pages.Except(remembered.Select(x => x.Page)).Take(MostPages))
            {
                if (await source.GetAsync(page, cancellationToken) is { } fund) funds.Add(fund);
                else tally.Skip($"{page}: its page gave nothing.");
            }
        }
        catch (SourceRefusedException refusal)
        {
            pages = [];
            tally.Note($"REVIEW: {refusal.Message} The rest was not asked.");
        }

        var categories = await work.Funds.GetCategoriesAsync(cancellationToken);
        var ours = (await work.Funds.GetAllWithManagersAsync(cancellationToken)).Select(x => FoundFundsCheck.ToIdentity(x, categories)).ToList();
        var report = FoundFundsCheck.Run(funds, ours, remembered);
        tally.Updated.AddRange(report.Reported);
        foreach (var note in report.Notes) tally.Note(note);
        if (report.Waiting > 0) tally.Note($"{report.Waiting} more were reported before and wait for a decision.");
        if (report.ToRemember.Count > 0) work.Enqueue(new FundsFound(report.ToRemember, time.UtcNow()));

        work.Enqueue(tally.ToRun(time.UtcNow(), pages.Count > 0));
        await work.SaveChangesAsync(cancellationToken);
        return pages.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Done) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
