using Meezan.Application.V1.Admin.Indices.ReadServices;
using Meezan.Application.V1.Admin.Jobs.ReadServices;
using Meezan.Application.V1.Admin.Shariah.ReadServices;
using Meezan.Application.V1.Admin.Stocks.ReadServices;
using Meezan.Application.V1.Admin.Sync.ReadServices;
using Meezan.Infrastructure.ReadServicesV1.Admin.Indices;
using Meezan.Infrastructure.ReadServicesV1.Admin.Jobs;
using Meezan.Infrastructure.ReadServicesV1.Admin.Shariah;
using Meezan.Infrastructure.ReadServicesV1.Admin.Stocks;
using Meezan.Infrastructure.ReadServicesV1.Admin.Sync;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.ReadServicesV1.Admin;

public static class DependencyInjection
{
    public static IServiceCollection AddAdminReadServices(this IServiceCollection services) => services
        .AddScoped<IStockAdminReadService, StockAdminReadService>()
        .AddScoped<IIndexAdminReadService, IndexAdminReadService>()
        .AddScoped<IShariahAdminReadService, ShariahAdminReadService>()
        .AddScoped<ISystemAdminReadService, SystemAdminReadService>()
        .AddScoped<ISyncRunReadService, SyncRunReadService>();
}
