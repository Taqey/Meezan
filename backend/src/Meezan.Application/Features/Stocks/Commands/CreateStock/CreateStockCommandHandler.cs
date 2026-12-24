using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Stocks.Common.Helpers;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Stocks.Commands.CreateStock;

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
