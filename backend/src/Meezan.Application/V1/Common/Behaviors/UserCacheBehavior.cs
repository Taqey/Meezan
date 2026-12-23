using MediatR;
using Meezan.Application.Common.Interfaces.Caching.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Common.Behaviors;

/// <summary>Drops the user's cached data before the response leaves, so the next read is never older than the write.</summary>
public sealed class UserCacheBehavior<TRequest, TResponse>(IAppCache cache, ICurrentUser user) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var response = await next(cancellationToken);
        if (request is IChangesUserData && response is IApiResponse { IsSuccess: true } && user.UserId is { } id)
        {
            await cache.RemoveByTagAsync(CacheTags.User(id), CancellationToken.None);
        }

        return response;
    }
}
