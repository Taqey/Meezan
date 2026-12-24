using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Application.Features.Market.Common.Helpers;

namespace Meezan.Application.Features.Market.Queries.GetMap;

public sealed class GetMapQueryHandler(IStockReadService stocks) : IRequestHandler<GetMapQuery, ApiResponse<IReadOnlyList<MapTileDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<MapTileDto>>> Handle(GetMapQuery request, CancellationToken cancellationToken)
    {
        var tiles = MarketMap.Of(request.Of ?? "", await stocks.GetAllAsync(cancellationToken), await stocks.GetIndicesAsync(cancellationToken), await stocks.GetSectorsAsync(cancellationToken));
        return tiles is null ? ApiResponse<IReadOnlyList<MapTileDto>>.NotFound(Messages.MapUnknown) : ApiResponse<IReadOnlyList<MapTileDto>>.Success(tiles, Messages.Done);
    }
}
