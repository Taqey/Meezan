using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetStockShariah;

public sealed class GetStockShariahQueryHandler(IStockReadService stocks) : IRequestHandler<GetStockShariahQuery, ApiResponse<ShariahReportDto>>
{
    public async Task<ApiResponse<ShariahReportDto>> Handle(GetStockShariahQuery request, CancellationToken cancellationToken) =>
        await stocks.GetShariahAsync(request.Ticker, cancellationToken) is { } report ? ApiResponse<ShariahReportDto>.Success(report, Messages.Done) : ApiResponse<ShariahReportDto>.NotFound(Messages.StockUnknown);
}
