using MediatR;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminStock;

public sealed class GetAdminStockQueryHandler(IStockAdminReadService stocks) : IRequestHandler<GetAdminStockQuery, ApiResponse<AdminStockDto>>
{
    public async Task<ApiResponse<AdminStockDto>> Handle(GetAdminStockQuery request, CancellationToken cancellationToken) =>
        await stocks.GetStockAsync(request.Ticker, cancellationToken) is { } stock
            ? ApiResponse<AdminStockDto>.Success(stock, Messages.Done)
            : ApiResponse<AdminStockDto>.NotFound(AdminMessages.StockUnknown);
}
