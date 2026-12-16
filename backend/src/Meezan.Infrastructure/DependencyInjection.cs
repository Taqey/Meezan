using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.NoSql;
using Meezan.Infrastructure.Caching;
using Meezan.Infrastructure.Extensions;
using Meezan.Infrastructure.NoSql;
using Meezan.Infrastructure.Services.Caching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Meezan.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructurePersistence(configuration);
        services.AddParsingServices();
        services.AddShariahServices();
        services.AddScrapingServices();
        services.AddFundServices(configuration);
        services.AddCachingServices(configuration);

        // 4-Layer Polyglot Persistence: L2 Redis Cloud + L3 MongoDB Atlas (Primary NoSQL)
        services.AddMemoryCache();
        services.AddSingleton<IMarketCacheService, HybridRedisCacheService>();
        services.AddSingleton<MongoDbContext>();
        services.AddSingleton<IMarketNoSqlStore, MongoMarketStore>();
        services.TryAddSingleton<IMarketCacheInvalidator, NoOpMarketCacheInvalidator>();

        return services;
    }
}
