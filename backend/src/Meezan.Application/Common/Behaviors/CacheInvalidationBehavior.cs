using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Behaviors;

public class CacheInvalidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IFundCacheService _cacheService;
    private readonly IMarketCacheInvalidator? _marketCacheInvalidator;

    public CacheInvalidationBehavior(
        IFundCacheService cacheService,
        IMarketCacheInvalidator? marketCacheInvalidator = null)
    {
        _cacheService = cacheService;
        _marketCacheInvalidator = marketCacheInvalidator;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var response = await next();

        // Only invalidate if the command succeeded
        if ((response is IResult result && result.IsFailure)
            || (response is IApiResponse api && !api.IsSuccess))
        {
            return response;
        }

        if (request is IInvalidatesFundCatalog)
        {
            await _cacheService.InvalidateCatalogAsync(cancellationToken);
        }

        if (request is IInvalidatesFundPrices)
        {
            await _cacheService.InvalidatePricesAsync(cancellationToken);
        }

        if (request is IInvalidatesMarketCache && _marketCacheInvalidator is not null)
        {
            await _marketCacheInvalidator.InvalidateMarketAsync(cancellationToken);
        }

        return response;
    }
}
