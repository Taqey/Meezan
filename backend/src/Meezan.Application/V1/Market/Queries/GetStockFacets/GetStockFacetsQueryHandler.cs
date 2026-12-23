using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Helpers;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetStockFacets;

public sealed class GetStockFacetsQueryHandler(IStockReadService stocks) : IRequestHandler<GetStockFacetsQuery, ApiResponse<StockFacetsDto>>
{
    public async Task<ApiResponse<StockFacetsDto>> Handle(GetStockFacetsQuery request, CancellationToken cancellationToken)
    {
        var indices = await stocks.GetIndicesAsync(cancellationToken);
        var sectors = await stocks.GetSectorsAsync(cancellationToken);
        return ApiResponse<StockFacetsDto>.Success(StockFacets.Count(await stocks.GetAllAsync(cancellationToken), request.Query, indices, sectors), Messages.Done);
    }
}
