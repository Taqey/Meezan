using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Infrastructure.ReadServicesV1.Academy;
using Meezan.Infrastructure.ReadServicesV1.Account;
using Meezan.Infrastructure.ReadServicesV1.Admin;
using Meezan.Infrastructure.ReadServicesV1.Assistant;
using Meezan.Infrastructure.ReadServicesV1.Market;
using Meezan.Infrastructure.ReadServicesV1.Money;
using Meezan.Infrastructure.ReadServicesV1.Portfolio;
using Meezan.Infrastructure.ReadServicesV1.Support;
using Meezan.Infrastructure.ReadServicesV1.Watch;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.ReadServicesV1;

public static class DependencyInjection
{
    public static IServiceCollection AddReadServicesV1(this IServiceCollection services) => services
        .AddScoped<IAccountReadService, AccountReadService>()
        .AddScoped<IMoneyReadService, MoneyReadService>()
        .AddScoped<IStockReadService, StockReadService>()
        .AddScoped<IFundReadService, FundReadService>()
        .AddScoped<IPortfolioReadService, PortfolioReadService>()
        .AddScoped<IAssumptionReadService, AssumptionReadService>()
        .AddScoped<IAssistantReadService, AssistantReadService>()
        .AddScoped<IWatchReadService, WatchReadService>()
        .AddScoped<ILegalReadService, LegalReadService>()
        .AddScoped<ILessonReadService, LessonReadService>()
        .AddAdminReadServices();
}
