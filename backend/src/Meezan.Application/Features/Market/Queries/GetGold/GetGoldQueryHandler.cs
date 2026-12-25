using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Market.Queries.GetGold;

public sealed class GetGoldQueryHandler(IGoldReadService gold) : IRequestHandler<GetGoldQuery, ApiResponse<GoldDto>>
{
    public async Task<ApiResponse<GoldDto>> Handle(GetGoldQuery request, CancellationToken cancellationToken) =>
        await gold.GetAsync(cancellationToken) is { } price ? ApiResponse<GoldDto>.Success(price, Messages.Done) : ApiResponse<GoldDto>.NotFound(Messages.GoldPriceMissing);
}
