using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Stocks.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Stocks.Commands.UpdateNumbers;

public sealed class UpdateNumbersCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<UpdateNumbersCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateNumbersCommand request, CancellationToken cancellationToken)
    {
        if (await work.Stocks.GetWithNumbersAsync(request.Ticker, cancellationToken) is not { } stock) return ApiResponse.NotFound(AdminMessages.StockUnknown);

        var (before, today, now) = (stock.ToNumbers(), time.CairoToday(), time.UtcNow());
        ManualNumbers.Apply(stock, request.Body, today, now);
        if (request.Body.Price is { } price) work.Enqueue(new PricesRecorded(PriceSeriesKind.Stock, stock.Ticker, [new(today, price)]));
        work.RecordChange(user, now, AuditEntities.StockNumbers, stock.Ticker, before, stock.ToNumbers(), MarketTags.ForStocks([stock.Ticker]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
