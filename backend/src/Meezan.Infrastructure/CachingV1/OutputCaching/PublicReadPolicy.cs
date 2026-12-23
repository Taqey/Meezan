using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Primitives;

namespace Meezan.Infrastructure.CachingV1.OutputCaching;

/// <summary>Caches a public answer per query and language. A request that carries a sign-in is never cached and never served from the cache.</summary>
internal sealed class PublicReadPolicy(TimeSpan duration, Func<HttpContext, IEnumerable<string>> tags) : IOutputCachePolicy
{
    public ValueTask CacheRequestAsync(OutputCacheContext context, CancellationToken cancellation)
    {
        var http = context.HttpContext;
        var isPublicRead = (HttpMethods.IsGet(http.Request.Method) || HttpMethods.IsHead(http.Request.Method))
            && StringValues.IsNullOrEmpty(http.Request.Headers.Authorization)
            && http.User.Identity?.IsAuthenticated != true;
        context.EnableOutputCaching = isPublicRead;
        context.AllowCacheLookup = isPublicRead;
        context.AllowCacheStorage = isPublicRead;
        if (!isPublicRead) return ValueTask.CompletedTask;

        context.AllowLocking = true;
        context.ResponseExpirationTimeSpan = duration;
        context.CacheVaryByRules.QueryKeys = "*";
        context.CacheVaryByRules.VaryByValues["lang"] = Language(http.Request.Headers.AcceptLanguage);
        foreach (var tag in tags(http)) context.Tags.Add(tag);
        return ValueTask.CompletedTask;
    }

    public ValueTask ServeFromCacheAsync(OutputCacheContext context, CancellationToken cancellation) => ValueTask.CompletedTask;

    public ValueTask ServeResponseAsync(OutputCacheContext context, CancellationToken cancellation)
    {
        var response = context.HttpContext.Response;
        if (response.StatusCode != StatusCodes.Status200OK || !StringValues.IsNullOrEmpty(response.Headers.SetCookie)) context.AllowCacheStorage = false;
        return ValueTask.CompletedTask;
    }

    /// <summary>Arabic unless English comes first, as in the contract. Raw header values would split the cache into dozens of copies.</summary>
    private static string Language(string? header) => header?.TrimStart().StartsWith("en", StringComparison.OrdinalIgnoreCase) == true ? "en" : "ar";
}
