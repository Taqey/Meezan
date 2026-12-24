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

namespace Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;

/// <summary>A stock without a price at the source keeps its last one; nothing is ever hidden or deleted here.</summary>
public sealed class RefreshStockQuotesCommandHandler(IUnitOfWork work, IStockQuoteSource source, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshStockQuotesCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshStockQuotesCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.Quotes, time.UtcNow());
        var stocks = await work.Stocks.GetManyWithNumbersAsync(request.Tickers, cancellationToken);
        if (stocks.Count == 0) return ApiResponse<SyncResultDto>.NotFound(AdminMessages.StocksUnknown);

        var quotes = (await source.GetAsync([.. stocks.Select(x => x.Ticker)], cancellationToken)).ToDictionary(x => x.Ticker, StringComparer.OrdinalIgnoreCase);
        var (today, now) = (time.CairoToday(), time.UtcNow());
        var (dividends, told) = (new List<StockEvent>(), new List<string>());
        foreach (var stock in stocks)
        {
            if (!quotes.TryGetValue(stock.Ticker, out var quote))
            {
                tally.Skip($"{stock.Ticker}: no price at the source.");
                continue;
            }

            if (StockQuoteUpdate.Apply(stock, quote, now) is { } note) tally.Note(note);
            work.Enqueue(new PricesRecorded(PriceSeriesKind.Stock, stock.Ticker, [new(today, quote.Price)]));
            tally.Updated.Add(stock.Ticker);
            if (quote.Dividends is null) continue;
            told.Add(stock.Ticker);
            dividends.AddRange(DividendRules.ToEvents(stock.Ticker, stock.Currency, quote.Price, quote.Dividends, tally.Note));
        }

        if (told.Count > 0) work.Enqueue(new StockEventsRecorded(dividends, told, now));

        if (tally.Updated.Count > 0) work.RecordChange(user, now, AuditEntities.Sync, SyncNames.Quotes, null, tally.ToResult(), MarketTags.ForStocks(tally.Updated));
        work.Enqueue(tally.ToRun(time.UtcNow()));
        await work.SaveChangesAsync(cancellationToken);
        return tally.Updated.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
