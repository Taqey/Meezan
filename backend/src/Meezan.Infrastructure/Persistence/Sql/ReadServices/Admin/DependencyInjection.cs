using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Audit;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Funds;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Indices;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Jobs;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Reference;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Shariah;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Stocks;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Support;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Sync;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin;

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
        .AddScoped<ISyncRunReadService, SyncRunReadService>()
        .AddScoped<IUserAdminReadService, UserAdminReadService>()
        .AddScoped<ISupportAdminReadService, SupportAdminReadService>();
}
