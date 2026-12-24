using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Infrastructure.Caching;
using Meezan.Infrastructure.Outbox;
using Meezan.Infrastructure.Persistence.Mongo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.Hosting;

public static class MeezanStorageExtensions
{
    /// <summary>SQL, MongoDB, cache and outbox of the new API. Reads the <c>MeezanStorage</c> section.</summary>
    public static IServiceCollection AddMeezanStorage(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(StorageOptions.SectionName).Get<StorageOptions>()
            ?? throw new InvalidOperationException($"The {StorageOptions.SectionName} section is missing.");
        LocalHostGuard.EnsureLocal(options);

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton(options);
        services.AddDbContextPool<MeezanDbContext>(db => db.UseMeezanSqlServer(options.Sql));
        services.AddSingleton<ISqlConnectionFactory>(new SqlConnectionFactory(options.Sql));
        services.AddSingleton<OutboxSignal>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton(_ => new MeezanMongoContext(new MongoClient(options.Mongo), options.MongoDatabase));
        services.AddSingleton<PriceSeriesStore>();
        services.AddSingleton<IPriceSeriesReadService>(provider => provider.GetRequiredService<PriceSeriesStore>());
        services.AddSingleton<IPriceSeriesWriter>(provider => provider.GetRequiredService<PriceSeriesStore>());
        services.AddSingleton<StockEventStore>();
        services.AddSingleton<IStockEventReadService>(provider => provider.GetRequiredService<StockEventStore>());
        services.AddSingleton<IStockEventWriter>(provider => provider.GetRequiredService<StockEventStore>());
        services.AddHostedService<MongoIndexWorker>();

        services.AddAppCache(options.Redis);

        services.AddSingleton<OutboxStore>();
        services.AddSingleton<FundNumbersRefresher>();
        services.AddSingleton<OutboxHandler>();
        services.AddHostedService<OutboxWorker>();
        return services;
    }
}
