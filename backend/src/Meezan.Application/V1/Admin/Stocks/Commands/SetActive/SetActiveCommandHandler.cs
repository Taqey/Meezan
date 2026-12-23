using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Commands.SetActive;

public sealed class SetActiveCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<SetActiveCommand, ApiResponse<BulkResultDto>>
{
    public async Task<ApiResponse<BulkResultDto>> Handle(SetActiveCommand request, CancellationToken cancellationToken)
    {
        var (tickers, isActive) = request.Body;
        var stocks = await work.Stocks.GetManyAsync(tickers, cancellationToken);
        if (stocks.Count == 0) return ApiResponse<BulkResultDto>.NotFound(AdminMessages.StocksUnknown);

        var changed = stocks.Where(x => x.IsActive != isActive).ToList();
        foreach (var stock in changed)
        {
            stock.IsActive = isActive;
            work.RecordChange(user, time.UtcNow(), AuditEntities.Stock, stock.Ticker, new { isActive = !isActive }, new { isActive });
        }

        if (changed.Count > 0) work.Enqueue(new CacheTagsChanged(MarketTags.ForStocks(changed.Select(x => x.Ticker))));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<BulkResultDto>.Success(new(changed.Count, [.. tickers.Except(stocks.Select(x => x.Ticker), StringComparer.OrdinalIgnoreCase)]), Messages.Saved);
    }
}
