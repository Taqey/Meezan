namespace Meezan.WebApi.Middleware;

/// <summary>
/// Appends public browser/CDN Cache-Control headers strictly to anonymous read-only market endpoints.
/// Never applies to /api/auth, /api/me, or /api/admin.
/// </summary>
public sealed class PublicCacheControlMiddleware
{
    private static readonly string[] PublicReadPrefixes =
    {
        "/api/stocks",
        "/api/funds",
        "/api/indices",
        "/api/market-snapshots",
        "/api/settings/public",
        "/api/public/learn",
        "/api/nosql",
    };

    private readonly RequestDelegate _next;

    public PublicCacheControlMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context)
    {
        if (HttpMethods.IsGet(context.Request.Method) && IsPublicMarketRead(context.Request.Path))
        {
            context.Response.OnStarting(() =>
            {
                if (context.Response.StatusCode == StatusCodes.Status200OK &&
                    !context.Response.Headers.ContainsKey("Cache-Control"))
                {
                    context.Response.Headers.CacheControl = "public, max-age=120, stale-while-revalidate=300";
                }
                return Task.CompletedTask;
            });
        }

        return _next(context);
    }

    private static bool IsPublicMarketRead(PathString path)
    {
        foreach (var prefix in PublicReadPrefixes)
        {
            if (path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
