using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Stocks.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Stocks.Commands.CreateStock;

public sealed class CreateStockCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<CreateStockCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(CreateStockCommand request, CancellationToken cancellationToken)
    {
        if (await work.Stocks.FindIdAsync(request.Ticker, cancellationToken) is not null) return ApiResponse.Conflict(AdminMessages.StockExists);
        if (request.Body.SectorId is { } sector && await work.Sectors.GetAsync(sector, cancellationToken) is null) return ApiResponse.Failure(AdminMessages.SectorUnknown);

        var stock = new Stock { Ticker = request.Ticker, OfficialNameAr = request.Body.OfficialNameAr };
        request.Body.Apply(stock);
        work.Stocks.Add(stock);
        work.RecordChange(user, time.UtcNow(), AuditEntities.Stock, stock.Ticker, null, request.Body, MarketTags.ForStocks([stock.Ticker]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
