using Meezan.Application.Common.Interfaces.Security;
using Meezan.Infrastructure.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Extensions;

public static class IdentityAppServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityAppServices(this IServiceCollection services)
    {
        services.AddScoped<IIdentityAuthService, IdentityAuthService>();
        services.AddScoped<IOAuthAppService, OAuthAppService>();
        services.AddScoped<IPasswordResetAppService, PasswordResetAppService>();
        services.AddScoped<ITwoFactorAppService, TwoFactorAppService>();
        return services;
    }
}
