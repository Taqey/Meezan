using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.NoSql;
using Meezan.Infrastructure.Caching;
using Meezan.Infrastructure.Extensions;
using Meezan.Infrastructure.NoSql;
using Meezan.Infrastructure.Persistence.Sql.Hosting;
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
        services.AddAssistantServices();
        services.AddCachingServices(configuration);

        // 4-Layer Polyglot Persistence: L2 Redis Cloud + L3 MongoDB Atlas (Primary NoSQL)
        services.AddMemoryCache();
        services.AddSingleton<IMarketCacheService, HybridRedisCacheService>();
        services.AddSingleton<MongoDbContext>();
        services.AddSingleton<IMarketNoSqlStore, MongoMarketStore>();
        services.AddScoped<Meezan.Application.Common.Interfaces.ReadServices.Market.INoSqlMarketReadService, Meezan.Infrastructure.Persistence.ReadServices.Market.NoSqlMarketReadService>();
        services.AddScoped<Meezan.Application.Common.Interfaces.ReadServices.Market.IMarketDataReadService, Meezan.Infrastructure.Persistence.ReadServices.Market.MarketDataReadService>();
        services.AddScoped<Meezan.Application.Common.Interfaces.ReadServices.Funds.IFundsListReadService, Meezan.Infrastructure.Persistence.ReadServices.Funds.FundsListReadService>();
        services.AddSingleton<Meezan.Application.Common.Interfaces.Persistence.IPersistenceExceptionDetector, Meezan.Infrastructure.Persistence.EfPersistenceExceptionDetector>();
        services.TryAddSingleton<IMarketCacheInvalidator, NoOpMarketCacheInvalidator>();

        if (configuration.GetSection(StorageOptions.SectionName).Exists()) services.AddMeezanStorage(configuration);

        return services;
    }
}
