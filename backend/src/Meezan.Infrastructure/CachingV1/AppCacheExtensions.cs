using Meezan.Application.Common.Interfaces.Caching.V1;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using ZiggyCreatures.Caching.Fusion;
using ZiggyCreatures.Caching.Fusion.Backplane.StackExchangeRedis;
using ZiggyCreatures.Caching.Fusion.Serialization.SystemTextJson;

namespace Meezan.Infrastructure.CachingV1;

internal static class AppCacheExtensions
{
    private const string RedisPrefix = "meezan:v1:";
    private static readonly TimeSpan TryRedisAgainAfter = TimeSpan.FromSeconds(2);

    public static IServiceCollection AddAppCache(this IServiceCollection services, string? redis)
    {
        services.AddFusionCache(AppCache.UserName);
        var shared = services.AddFusionCache(AppCache.SharedName).WithOptions(options =>
        {
            options.CacheKeyPrefix = RedisPrefix;
            options.DistributedCacheCircuitBreakerDuration = TryRedisAgainAfter;
            options.BackplaneCircuitBreakerDuration = TryRedisAgainAfter;
        });
        if (!string.IsNullOrWhiteSpace(redis))
        {
            services.AddSingleton(provider => new RedisConnection(redis, provider.GetRequiredService<ILogger<RedisConnection>>()));
            shared.WithSerializer(new FusionCacheSystemTextJsonSerializer(new JsonSerializerOptions { IncludeFields = true }))
                .WithDistributedCache(provider => new RedisCache(new RedisCacheOptions
                {
                    ConnectionMultiplexerFactory = provider.GetRequiredService<RedisConnection>().GetAsync
                }))
                .WithBackplane(provider => new RedisBackplane(new RedisBackplaneOptions
                {
                    ConnectionMultiplexerFactory = provider.GetRequiredService<RedisConnection>().GetAsync
                }));
        }

        services.AddSingleton<IAppCache, AppCache>();
        return services;
    }
}
