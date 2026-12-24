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

namespace Meezan.Application.Features.DataSources.Commands.RefreshStockFundamentals;

/// <summary>Saves every few stocks, so a run that stops keeps what it had.</summary>
public sealed class RefreshStockFundamentalsCommandHandler(IUnitOfWork work, IStockFundamentalsSource source, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshStockFundamentalsCommand, ApiResponse<SyncResultDto>>
{
    private const int SaveEvery = 20;

    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshStockFundamentalsCommand request, CancellationToken cancellationToken)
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

                StockFundamentalsUpdate.Apply(stock, accounts, time.CairoToday(), time.UtcNow());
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
