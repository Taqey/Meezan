namespace Meezan.Application.Common.Interfaces.Caching;

/// <summary>
/// Marker interface for MediatR commands whose successful execution invalidates
/// the HTTP/market output cache via <c>CacheInvalidationBehavior</c>.
/// </summary>
public interface IInvalidatesMarketCache
{
}
