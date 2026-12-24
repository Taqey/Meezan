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

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshAccounts;

/// <summary>Saves every few stocks, so a run that stops keeps what it had.</summary>
public sealed class RefreshAccountsCommandHandler(IUnitOfWork work, IAccountsSource source, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshAccountsCommand, ApiResponse<SyncResultDto>>
{
    private const int SaveEvery = 20;

    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshAccountsCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.Accounts, time.UtcNow());
        foreach (var batch in (await work.Stocks.GetManyWithNumbersAsync(null, cancellationToken)).Chunk(SaveEvery))
        {
            foreach (var stock in batch)
            {
                if (await source.GetAsync(stock.Ticker, cancellationToken) is not { } accounts)
                {
                    tally.Skip($"{stock.Ticker}: no numbers at the source.");
                    continue;
                }

                AccountsUpdate.Apply(stock, accounts, time.CairoToday(), time.UtcNow());
                tally.Updated.Add(stock.Ticker);
            }

            work.Enqueue(new CacheTagsChanged(MarketTags.ForStocks(batch.Select(x => x.Ticker))));
            await work.SaveChangesAsync(cancellationToken);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.Accounts, null, tally.ToResult());
        work.Enqueue(tally.ToRun(time.UtcNow()));
        await work.SaveChangesAsync(cancellationToken);
        return tally.Updated.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
