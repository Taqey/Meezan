using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Stocks.Commands.ImportGrowth;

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
