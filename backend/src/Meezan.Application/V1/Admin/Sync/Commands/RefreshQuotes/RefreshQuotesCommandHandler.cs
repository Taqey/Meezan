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

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshQuotes;

/// <summary>A stock without a price at the source keeps its last one; nothing is ever hidden or deleted here.</summary>
public sealed class RefreshQuotesCommandHandler(IUnitOfWork work, IQuoteSource source, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshQuotesCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshQuotesCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.Quotes, time.UtcNow());
        var stocks = await work.Stocks.GetManyWithNumbersAsync(request.Tickers, cancellationToken);
        if (stocks.Count == 0) return ApiResponse<SyncResultDto>.NotFound(AdminMessages.StocksUnknown);

        var quotes = (await source.GetAsync([.. stocks.Select(x => x.Ticker)], cancellationToken)).ToDictionary(x => x.Ticker, StringComparer.OrdinalIgnoreCase);
        var (today, now) = (time.CairoToday(), time.UtcNow());
        foreach (var stock in stocks)
        {
            if (!quotes.TryGetValue(stock.Ticker, out var quote))
            {
                tally.Skip($"{stock.Ticker}: no price at the source.");
                continue;
            }

            if (QuoteUpdate.Apply(stock, quote, now) is { } note) tally.Note(note);
            work.Enqueue(new PricesRecorded(PriceSeriesKind.Stock, stock.Ticker, [new(today, quote.Price)]));
            tally.Updated.Add(stock.Ticker);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, now, AuditEntities.Sync, SyncNames.Quotes, null, tally.ToResult(), MarketTags.ForStocks(tally.Updated));
        work.Enqueue(tally.ToRun(time.UtcNow()));
        await work.SaveChangesAsync(cancellationToken);
        return tally.Updated.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
