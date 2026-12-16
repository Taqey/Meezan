using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Meezan.WebApi.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;

namespace Meezan.WebApi.Extensions;

/// <summary>
/// Centralizes HTTP performance, resilience, and security middleware registration
/// (Response Compression, Rate Limiting, Output Caching, and Security Headers).
/// </summary>
public static class WebApiPerformanceExtensions
{
    public const string MarketRead60Policy = "MarketRead60";
    public const string MarketRead300Policy = "MarketRead300";
    public const string MarketCacheTag = "market";
    public const string AuthStrictRateLimitPolicy = "auth-strict";
    public const string LoadTestBypassHeader = "X-Load-Test";

    public static IServiceCollection AddWebApiPerformance(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
            options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
            {
                "application/json",
                "application/problem+json",
                "image/svg+xml"
            });
        });

        services.Configure<BrotliCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Fastest;
        });

        services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Fastest;
        });

        services.AddOutputCache(options =>
        {
            options.MaximumBodySize = 8 * 1024 * 1024;
            options.SizeLimit = 256 * 1024 * 1024;

            // Event-driven persistent cache: stays resident through nights/weekends/holidays
            // and is evicted immediately via IMarketCacheInvalidator when data changes.
            options.AddPolicy(MarketRead60Policy, policy =>
                policy.Expire(TimeSpan.FromDays(7))
                      .SetLocking(true)
                      .SetVaryByQuery("*")
                      .SetVaryByHeader("Accept-Encoding")
                      .Tag(MarketCacheTag));

            options.AddPolicy(MarketRead300Policy, policy =>
                policy.Expire(TimeSpan.FromDays(7))
                      .SetLocking(true)
                      .SetVaryByQuery("*")
                      .SetVaryByHeader("Accept-Encoding")
                      .Tag(MarketCacheTag));
        });

        var rateLimitEnabled = configuration.GetValue("RateLimiting:Enabled", true);
        var globalPermitLimit = configuration.GetValue("RateLimiting:GlobalPermitPerMinute", 300);
        var authPermitLimit = configuration.GetValue("RateLimiting:AuthPermitPerMinute", 20);
        var loadTestBypassSecret = configuration["RateLimiting:LoadTestBypassSecret"];

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        Math.Ceiling(retryAfter.TotalSeconds).ToString();
                }

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    error = "TooManyRequests",
                    message = "تم تجاوز الحد المسموح للطلبات مؤقتاً. يرجى المحاولة بعد قليل."
                }, cancellationToken);
            };

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                if (!rateLimitEnabled)
                    return RateLimitPartition.GetNoLimiter("disabled");

                if (IsValidLoadTestBypass(httpContext, loadTestBypassSecret))
                    return RateLimitPartition.GetNoLimiter("load-test-bypass");

                var clientIp = ResolveClientIp(httpContext);
                return RateLimitPartition.GetSlidingWindowLimiter(
                    partitionKey: $"global:{clientIp}",
                    factory: _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = globalPermitLimit,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            options.AddPolicy(AuthStrictRateLimitPolicy, httpContext =>
            {
                if (!rateLimitEnabled)
                    return RateLimitPartition.GetNoLimiter("disabled");

                var clientIp = ResolveClientIp(httpContext);
                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: $"auth:{clientIp}",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = authPermitLimit,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });
        });

        return services;
    }

    public static WebApplication UseWebApiPerformance(this WebApplication app)
    {
        app.UseMiddleware<SecurityHeadersMiddleware>();
        app.UseMiddleware<PublicCacheControlMiddleware>();
        app.UseRateLimiter();
        app.UseResponseCompression();
        app.UseOutputCache();

        return app;
    }

    /// <summary>
    /// Validates the <c>X-Load-Test</c> header against <c>RateLimiting:LoadTestBypassSecret</c>
    /// using constant-time comparison. Never active when the secret is unset/empty.
    /// </summary>
    public static bool IsValidLoadTestBypass(HttpContext context, string? configuredSecret)
    {
        if (string.IsNullOrWhiteSpace(configuredSecret))
            return false;

        if (!context.Request.Headers.TryGetValue(LoadTestBypassHeader, out var headerValues))
            return false;

        var provided = headerValues.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(provided))
            return false;

        var expectedBytes = Encoding.UTF8.GetBytes(configuredSecret.Trim());
        var providedBytes = Encoding.UTF8.GetBytes(provided.Trim());
        return expectedBytes.Length == providedBytes.Length
            && CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }

    private static string ResolveClientIp(HttpContext context)
    {
        var remoteIp = context.Connection.RemoteIpAddress;
        if (remoteIp is not null && IsTrustedProxy(remoteIp))
        {
            var forwarded = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwarded))
            {
                var parts = forwarded.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                for (var i = parts.Length - 1; i >= 0; i--)
                {
                    if (System.Net.IPAddress.TryParse(parts[i], out var parsed) && !IsTrustedProxy(parsed))
                    {
                        return parsed.ToString();
                    }
                }
            }
        }
        return remoteIp?.ToString() ?? "unknown";
    }

    private static bool IsTrustedProxy(System.Net.IPAddress ip)
    {
        if (System.Net.IPAddress.IsLoopback(ip)) return true;
        var mapped = ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4() : ip;
        if (mapped.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork) return false;
        var bytes = mapped.GetAddressBytes();
        return bytes[0] == 10
            || (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
            || (bytes[0] == 192 && bytes[1] == 168);
    }
}
