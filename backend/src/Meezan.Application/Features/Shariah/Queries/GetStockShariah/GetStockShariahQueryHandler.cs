using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Shariah.Queries.GetStockShariah;

public sealed class GetStockShariahQueryHandler(IStockReadService stocks) : IRequestHandler<GetStockShariahQuery, ApiResponse<ShariahReportDto>>
{
    public async Task<ApiResponse<ShariahReportDto>> Handle(GetStockShariahQuery request, CancellationToken cancellationToken) =>
        await stocks.GetShariahAsync(request.Ticker, cancellationToken) is { } report ? ApiResponse<ShariahReportDto>.Success(report, Messages.Done) : ApiResponse<ShariahReportDto>.NotFound(Messages.StockUnknown);
}
