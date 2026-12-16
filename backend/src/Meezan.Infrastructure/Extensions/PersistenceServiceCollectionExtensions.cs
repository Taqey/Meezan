using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Interfaces.Queries.RemovalCandidates;
using Meezan.Application.Common.Interfaces.Queries.Search;
using Meezan.Application.Common.Interfaces.Queries.Settings;
using Meezan.Application.Common.Interfaces.Queries.Stocks;
using Meezan.Application.Common.Interfaces.Repositories.Indices;
using Meezan.Application.Common.Interfaces.Repositories.Learning;
using Meezan.Application.Common.Interfaces.Repositories.Profile;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Infrastructure.Persistence;
using Meezan.Infrastructure.Persistence.Dapper;
using Meezan.Infrastructure.Persistence.Dapper.Queries;
using Meezan.Infrastructure.Persistence.Queries.RemovalCandidates;
using Meezan.Infrastructure.Persistence.Queries.Stocks;
using Meezan.Infrastructure.Persistence.Repositories.Common;
using Meezan.Infrastructure.Persistence.Repositories.Indices;
using Meezan.Infrastructure.Persistence.Repositories.Learning;
using Meezan.Infrastructure.Persistence.Repositories.Profile;
using Meezan.Infrastructure.Persistence.Repositories.Sectors;
using Meezan.Infrastructure.Persistence.Repositories.Stocks;
using Meezan.Infrastructure.Persistence.Repositories.SystemSettings;
using Meezan.Infrastructure.Services.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Extensions;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContextPool<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString), poolSize: 128);

        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();

        services.AddScoped<IIndexRepository, IndexRepository>();
        services.AddScoped<IStockRepository, StockRepository>();
        services.AddScoped<ISectorRepository, SectorRepository>();
        services.AddScoped<IStockManagementReadQuery, StockManagementReadQuery>();
        services.AddScoped<IRemovalCandidatesReadQuery, RemovalCandidatesReadQuery>();
        services.AddScoped<IUploadHistoryRepository, UploadHistoryRepository>();
        services.AddScoped<IJobSettingRepository, JobSettingRepository>();
        services.AddScoped<ILearningLessonRepository, LearningLessonRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<ISiteSettingRepository, SiteSettingRepository>();
        services.AddScoped<IPublicSearchReadQuery, DapperPublicSearchReadQuery>();
        services.AddScoped<ILearningReadQuery, DapperLearningReadQuery>();
        services.AddScoped<IUserProfileReadQuery, DapperUserProfileReadQuery>();
        services.AddScoped<ISiteSettingsReadQuery, DapperSiteSettingsReadQuery>();
        services.AddScoped<IShariahAdminService, ShariahAdminService>();
        services.AddScoped<IMarketDataAdminService, MarketDataAdminService>();
        services.AddScoped<IStockAdminService, StockAdminService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
