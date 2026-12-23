using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Stocks.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Stocks.Commands.UpdateStock;

public sealed class UpdateStockCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<UpdateStockCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateStockCommand request, CancellationToken cancellationToken)
    {
        if (await work.Stocks.GetWithNumbersAsync(request.Ticker, cancellationToken) is not { } stock) return ApiResponse.NotFound(AdminMessages.StockUnknown);
        if (request.Body.SectorId is { } sector && await work.Sectors.GetAsync(sector, cancellationToken) is null) return ApiResponse.Failure(AdminMessages.SectorUnknown);

        var (before, now) = (stock.ToBody(), time.UtcNow());
        request.Body.Apply(stock);
        if (before.Currency != stock.Currency) StockNumbers.Revalue(stock, now);
        work.RecordChange(user, now, AuditEntities.Stock, stock.Ticker, before, request.Body, MarketTags.ForStocks([stock.Ticker]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
