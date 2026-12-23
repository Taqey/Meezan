using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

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
        return services;
    }
}
