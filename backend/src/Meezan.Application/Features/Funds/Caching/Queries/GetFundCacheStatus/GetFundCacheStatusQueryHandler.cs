using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Caching;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Caching.Queries.GetFundCacheStatus;

public sealed class GetFundCacheStatusQueryHandler : IRequestHandler<GetFundCacheStatusQuery, ApiResponse<CacheStatusDto>>
{
    private readonly IFundCacheService _cacheService;

    public GetFundCacheStatusQueryHandler(IFundCacheService cacheService)
    {
        _cacheService = cacheService;
    }

    public async Task<ApiResponse<CacheStatusDto>> Handle(GetFundCacheStatusQuery request, CancellationToken cancellationToken)
    {
        var status = await _cacheService.GetStatusAsync(cancellationToken);
        return ApiResponse<CacheStatusDto>.Success(status);
    }
}
