using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.RefreshGold;

/// <summary>Reads one page once. The price keeps the day and time the page gives it, never those of the reading.</summary>
public sealed class RefreshGoldCommandHandler(IUnitOfWork work, IGoldSource source, IGoldHistory history, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshGoldCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshGoldCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.Gold, time.UtcNow());
        var succeeded = false;
        try
        {
            succeeded = await GoldUpdate.TryApplyAsync(work, await source.GetAsync(cancellationToken), history, tally, time.UtcNow(), cancellationToken);
        }
        catch (SourceRefusedException refusal)
        {
            tally.Skip($"REVIEW: {refusal.Message} The last price stays.");
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.Gold, null, tally.ToResult(), CacheTags.Assumptions);
        work.Enqueue(tally.ToRun(time.UtcNow(), succeeded));
        await work.SaveChangesAsync(cancellationToken);
        return succeeded ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
