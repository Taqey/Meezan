using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Academy;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Account;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Assistant;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Market;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Money;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Portfolio;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Support;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Watch;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices;

public static class DependencyInjection
{
    public static IServiceCollection AddReadServices(this IServiceCollection services) => services
        .AddScoped<IAccountReadService, AccountReadService>()
        .AddScoped<IMoneyReadService, MoneyReadService>()
        .AddScoped<IStockReadService, StockReadService>()
        .AddScoped<IFundReadService, FundReadService>()
        .AddScoped<IPortfolioReadService, PortfolioReadService>()
        .AddScoped<IAssumptionReadService, AssumptionReadService>()
        .AddScoped<IGoldReadService, GoldReadService>()
        .AddScoped<IAssistantReadService, AssistantReadService>()
        .AddScoped<IWatchReadService, WatchReadService>()
        .AddScoped<ILegalReadService, LegalReadService>()
        .AddScoped<ILessonReadService, LessonReadService>()
        .AddAdminReadServices();
}
