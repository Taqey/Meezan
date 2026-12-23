using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Stocks.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Queries.GetStock;

public sealed class GetAdminStockQueryHandler(IStockAdminReadService stocks) : IRequestHandler<GetAdminStockQuery, ApiResponse<AdminStockDto>>
{
    public async Task<ApiResponse<AdminStockDto>> Handle(GetAdminStockQuery request, CancellationToken cancellationToken) =>
        await stocks.GetStockAsync(request.Ticker, cancellationToken) is { } stock
            ? ApiResponse<AdminStockDto>.Success(stock, Messages.Done)
            : ApiResponse<AdminStockDto>.NotFound(AdminMessages.StockUnknown);
}
