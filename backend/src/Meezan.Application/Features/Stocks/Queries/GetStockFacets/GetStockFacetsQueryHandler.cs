using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Helpers;

namespace Meezan.Application.Features.Stocks.Queries.GetStockFacets;

public sealed class GetStockFacetsQueryHandler(IStockReadService stocks) : IRequestHandler<GetStockFacetsQuery, ApiResponse<StockFacetsDto>>
{
    public async Task<ApiResponse<StockFacetsDto>> Handle(GetStockFacetsQuery request, CancellationToken cancellationToken)
    {
        var indices = await stocks.GetIndicesAsync(cancellationToken);
        var sectors = await stocks.GetSectorsAsync(cancellationToken);
        return ApiResponse<StockFacetsDto>.Success(StockFacets.Count(await stocks.GetAllAsync(cancellationToken), request.Query, indices, sectors), Messages.Done);
    }
}
