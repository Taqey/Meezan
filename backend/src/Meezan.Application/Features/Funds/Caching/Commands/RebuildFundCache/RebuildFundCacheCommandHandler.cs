using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Caching.Commands.RebuildFundCache;

public sealed class RebuildFundCacheCommandHandler : IRequestHandler<RebuildFundCacheCommand, ApiResponse<string>>
{
    private readonly IFundCacheService _cacheService;

    public RebuildFundCacheCommandHandler(IFundCacheService cacheService)
    {
        _cacheService = cacheService;
    }

    public async Task<ApiResponse<string>> Handle(RebuildFundCacheCommand request, CancellationToken cancellationToken)
    {
        await _cacheService.RebuildAllAsync(cancellationToken);
        return ApiResponse<string>.Success("Fund cache rebuilt successfully.");
    }
}
