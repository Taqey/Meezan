using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.HostingV1;

/// <summary>Per address: 300 requests a minute, and 20 on sign-in endpoints.</summary>
public static class RateLimits
{
    public const string Auth = "v1-auth";

    public static IServiceCollection AddRateLimitsV1(this IServiceCollection services, IConfiguration configuration)
    {
        var all = configuration.GetValue("RateLimits:PerMinute", 300);
        var auth = configuration.GetValue("RateLimits:AuthPerMinute", 20);
        return services.AddRateLimiter(options =>
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http => PerMinute(http, all));
            options.AddPolicy(Auth, http => PerMinute(http, auth));
            options.OnRejected = async (context, _) =>
            {
                context.HttpContext.Response.Headers.RetryAfter = "60";
                await ErrorReplies.WriteAsync(context.HttpContext, StatusCodes.Status429TooManyRequests);
            };
        });
    }

    private static RateLimitPartition<string> PerMinute(HttpContext http, int permits) =>
        RateLimitPartition.GetSlidingWindowLimiter(http.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new SlidingWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = TimeSpan.FromMinutes(1),
            SegmentsPerWindow = 6,
        });
}
