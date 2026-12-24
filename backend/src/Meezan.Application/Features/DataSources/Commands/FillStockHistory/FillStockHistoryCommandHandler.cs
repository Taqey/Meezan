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
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Commands.FillStockHistory;

public sealed class FillStockHistoryCommandHandler(IUnitOfWork work, IStockHistorySource source, IStockPriceGaps gaps, ICurrentUser user, TimeProvider time) : IRequestHandler<FillStockHistoryCommand, ApiResponse<SyncResultDto>>
{
    /// <summary>Five for the longest range, and enough before it that a replaced history does not lose the days we hold.</summary>
    private const int Years = 7;
    private const int MostSilent = 3;

    public async Task<ApiResponse<SyncResultDto>> Handle(FillStockHistoryCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.StockHistory, time.UtcNow());
        var stocks = await work.Stocks.GetManyWithNumbersAsync(request.Tickers, cancellationToken);
        if (stocks.Count == 0) return ApiResponse<SyncResultDto>.NotFound(AdminMessages.StocksUnknown);

        var from = time.CairoToday().AddYears(-Years);
        var (silent, stopped) = (0, false);
        foreach (var stock in stocks)
        {
            var answer = await source.GetAsync(stock.Ticker, Years, cancellationToken);
            silent = answer.Outcome == StockHistoryOutcome.NoAnswer ? silent + 1 : 0;
            if (answer.Outcome != StockHistoryOutcome.Found) tally.Skip($"{stock.Ticker}: {answer.Reason}");
            if (answer.Outcome == StockHistoryOutcome.Refused || silent == MostSilent)
            {
                stopped = true;
                tally.Note($"Stopped at {stock.Ticker}: the source {(silent > 0 ? "is silent" : "refused")}.");
                break;
            }

            if (answer.Outcome != StockHistoryOutcome.Found) continue;
            var points = StockHistory.Clean(answer.Points, from, time.CairoToday(), text => tally.Note($"{stock.Ticker}: {text}"));
            if (StockHistory.Doubt(points, stock.Quote?.Price, stock.Quote is { } quote ? CairoTime.DayOf(quote.AsOf) : null) is { } doubt)
            {
                tally.Skip($"{stock.Ticker}: left out, {doubt}.");
                continue;
            }

            var result = await gaps.CompareAsync(stock.Ticker, from, points, cancellationToken);
            var changes = StockHistoryChange.For(stock.Ticker, points, result, request.Overwrite, time.UtcNow(), tally.Note);
            if (changes.Count == 0) continue;
            foreach (var change in changes) work.Enqueue(change);
            tally.Updated.Add(stock.Ticker);
            await work.SaveChangesAsync(cancellationToken);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.StockHistory, null, tally.ToResult(), MarketTags.ForStocks(tally.Updated));
        work.Enqueue(tally.ToRun(time.UtcNow(), !stopped));
        await work.SaveChangesAsync(cancellationToken);
        return stopped ? ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown) : ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved);
    }
}
