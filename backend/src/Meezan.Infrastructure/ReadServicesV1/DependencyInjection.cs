using Meezan.Application.V1.Account.ReadServices;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Infrastructure.ReadServicesV1.Account;
using Meezan.Infrastructure.ReadServicesV1.Admin;
using Meezan.Infrastructure.ReadServicesV1.Money;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.ReadServicesV1;

public static class DependencyInjection
{
    public static IServiceCollection AddReadServicesV1(this IServiceCollection services) => services
        .AddScoped<IAccountReadService, AccountReadService>()
        .AddScoped<IMoneyReadService, MoneyReadService>()
        .AddAdminReadServices();
}
