using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Stocks.Commands.ImportGrowth;

public sealed class ImportGrowthCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<ImportGrowthCommand, ApiResponse<BulkResultDto>>
{
    public async Task<ApiResponse<BulkResultDto>> Handle(ImportGrowthCommand request, CancellationToken cancellationToken)
    {
        var (body, now) = (request.Body, time.UtcNow());
        var rows = body.Rows.ToDictionary(x => x.Ticker, StringComparer.OrdinalIgnoreCase);
        var stocks = await work.Stocks.GetManyWithNumbersAsync([.. rows.Keys], cancellationToken);
        if (stocks.Count == 0) return ApiResponse<BulkResultDto>.NotFound(AdminMessages.StocksUnknown);

        foreach (var stock in stocks)
        {
            var numbers = stock.Fundamentals ??= new StockFundamentals { Source = body.Source, AsOf = body.AsOf };
            (numbers.EarningsGrowthPct, numbers.RevenueGrowthPct) = (rows[stock.Ticker].EarningsGrowthPct, rows[stock.Ticker].RevenueGrowthPct);
            (numbers.GrowthAsOf, numbers.GrowthSource) = (body.AsOf, body.Source);
            StockNumbers.Revalue(stock, now);
        }

        work.RecordChange(user, now, AuditEntities.StockNumbers, "growth", null, new { body.Source, body.AsOf, stocks.Count }, MarketTags.ForStocks(stocks.Select(x => x.Ticker)));
        await work.SaveChangesAsync(cancellationToken);
        var unknown = rows.Keys.Except(stocks.Select(x => x.Ticker), StringComparer.OrdinalIgnoreCase).Take(AdminRules.MaxTickers);
        return ApiResponse<BulkResultDto>.Success(new(stocks.Count, [.. unknown]), Messages.Saved);
    }
}
