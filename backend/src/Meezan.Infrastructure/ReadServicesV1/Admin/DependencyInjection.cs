using Meezan.Application.V1.Admin.Audit.ReadServices;
using Meezan.Application.V1.Admin.Funds.ReadServices;
using Meezan.Application.V1.Admin.Indices.ReadServices;
using Meezan.Application.V1.Admin.Jobs.ReadServices;
using Meezan.Application.V1.Admin.Reference.ReadServices;
using Meezan.Application.V1.Admin.Shariah.ReadServices;
using Meezan.Application.V1.Admin.Stocks.ReadServices;
using Meezan.Application.V1.Admin.Sync.ReadServices;
using Meezan.Infrastructure.ReadServicesV1.Admin.Audit;
using Meezan.Infrastructure.ReadServicesV1.Admin.Funds;
using Meezan.Infrastructure.ReadServicesV1.Admin.Indices;
using Meezan.Infrastructure.ReadServicesV1.Admin.Jobs;
using Meezan.Infrastructure.ReadServicesV1.Admin.Reference;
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
        .AddScoped<IFundAdminReadService, FundAdminReadService>()
        .AddScoped<IAuditReadService, AuditReadService>()
        .AddScoped<IReferenceAdminReadService, ReferenceAdminReadService>()
        .AddScoped<ISystemAdminReadService, SystemAdminReadService>()
        .AddScoped<ISyncRunReadService, SyncRunReadService>();
}
