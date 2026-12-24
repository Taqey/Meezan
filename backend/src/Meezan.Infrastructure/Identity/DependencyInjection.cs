using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Infrastructure.Email;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Infrastructure.Persistence.Sql.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Meezan.Infrastructure.Identity;

public static class DependencyInjection
{
    /// <param name="mailFolder">Writes emails there instead of sending them; null sends through SMTP.</param>
    public static IServiceCollection AddAccounts(this IServiceCollection services, IConfiguration configuration, SessionSettings session, string? mailFolder)
    {
        services.AddDataProtection();
        services.AddIdentityCore<MeezanUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = string.Empty;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<MeezanDbContext>()
            .AddDefaultTokenProviders();
        services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromMinutes(15));

        services.AddSingleton(session);
        services.AddSingleton<ISessionTokens, SessionTokens>();
        services.AddScoped<IUserAccounts, UserAccounts>();
        services.AddSingleton(configuration.GetSection(GoogleOptions.SectionName).Get<GoogleOptions>() ?? new());
        services.AddSingleton<IConfigurationManager<OpenIdConnectConfiguration>>(_ => new ConfigurationManager<OpenIdConnectConfiguration>(GoogleIdentity.Discovery, new OpenIdConnectConfigurationRetriever()));
        services.AddSingleton<IGoogleIdentity, GoogleIdentity>();
        if (mailFolder is null) services.AddSingleton<IAccountEmails>(new SmtpAccountEmails(configuration.GetSection(SmtpOptions.SectionName).Get<SmtpOptions>() ?? new()));
        else services.AddSingleton<IAccountEmails>(provider => new LocalAccountEmails(mailFolder, provider.GetRequiredService<TimeProvider>()));
        return services;
    }
}
