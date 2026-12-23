using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Helpers;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetMap;

public sealed class GetMapQueryHandler(IStockReadService stocks) : IRequestHandler<GetMapQuery, ApiResponse<IReadOnlyList<MapTileDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<MapTileDto>>> Handle(GetMapQuery request, CancellationToken cancellationToken)
    {
        var tiles = MarketMap.Of(request.Of ?? "", await stocks.GetAllAsync(cancellationToken), await stocks.GetIndicesAsync(cancellationToken), await stocks.GetSectorsAsync(cancellationToken));
        return tiles is null ? ApiResponse<IReadOnlyList<MapTileDto>>.NotFound(Messages.MapUnknown) : ApiResponse<IReadOnlyList<MapTileDto>>.Success(tiles, Messages.Done);
    }
}
