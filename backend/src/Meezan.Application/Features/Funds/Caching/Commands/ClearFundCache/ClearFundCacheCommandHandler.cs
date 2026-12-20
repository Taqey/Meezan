using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Caching.Commands.ClearFundCache;

public sealed class ClearFundCacheCommandHandler : IRequestHandler<ClearFundCacheCommand, ApiResponse<string>>
{
    private readonly IFundCacheService _cacheService;

    public ClearFundCacheCommandHandler(IFundCacheService cacheService)
    {
        _cacheService = cacheService;
    }

    public async Task<ApiResponse<string>> Handle(ClearFundCacheCommand request, CancellationToken cancellationToken)
    {
        await _cacheService.ClearFundCacheAsync(cancellationToken);
        return ApiResponse<string>.Success("Fund cache cleared successfully for application prefix.");
    }
}
