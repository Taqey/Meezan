using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.V1;
using Meezan.Infrastructure.AdminV1;
using Meezan.Infrastructure.CachingV1.OutputCaching;
using Meezan.Infrastructure.IdentityV1;
using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Meezan.Infrastructure.ReadServicesV1;
using Meezan.WebApi.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.IdentityModel.Tokens;

namespace Meezan.WebApi.HostingV1;

/// <summary>The whole host of /api/v1. The old API is not part of it: none of its services, jobs or connections start here.</summary>
public static class MeezanApiV1
{
    private const string LocalUrl = "http://localhost:5080";
    private static readonly TimeSpan ClockSkew = TimeSpan.FromSeconds(30);
    private const string LocalOrigins = "local-origins";

    public static async Task RunAsync(WebApplicationBuilder builder)
    {
        var isLocal = builder.Environment.IsEnvironment(LocalMachine.EnvironmentName);
        AddServices(builder, isLocal);
        var app = builder.Build();
        UsePipeline(app, isLocal);
        await app.RunAsync();
    }

    private static void AddServices(WebApplicationBuilder builder, bool isLocal)
    {
        var (services, configuration) = (builder.Services, builder.Configuration);
        var session = configuration.GetSection(SessionSettings.SectionName).Get<SessionSettings>() ?? new();
        string? mailFolder = null;
        var filesFolder = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
        if (isLocal)
        {
            if (configuration.GetValue<bool>("MeezanStorage:AllowRemoteHosts")) throw new InvalidOperationException("The Local environment only accepts databases on this machine.");
            var machine = LocalMachine.From(builder);
            (mailFolder, filesFolder) = (machine.MailFolder, machine.FilesFolder);
            if (string.IsNullOrEmpty(session.SigningKey)) session.SigningKey = machine.SigningKey();
            if (string.IsNullOrEmpty(configuration["urls"])) builder.WebHost.UseUrls(LocalUrl);
            services.AddCors(cors => cors.AddPolicy(LocalOrigins, policy => policy.SetIsOriginAllowed(origin => new Uri(origin).IsLoopback).AllowAnyHeader().AllowAnyMethod()));
        }

        KeepUsersOutOfLogs(builder.Logging);
        builder.WebHost.ConfigureKestrel(kestrel =>
        {
            kestrel.AddServerHeader = false;
            kestrel.Limits.MaxRequestBodySize = 1024 * 1024;
        });

        services.AddMeezanStorage(configuration);
        services.AddMeezanOutputCache();
        services.AddReadServicesV1();
        services.AddAdminV1(filesFolder, jobsOn: !isLocal);
        services.AddIdentityV1(configuration, session, mailFolder);
        services.AddApplicationV1();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services.AddRateLimitsV1(configuration);
        services.AddResponseCompression(compression =>
        {
            compression.EnableForHttps = true;
            compression.Providers.Add<BrotliCompressionProvider>();
            compression.Providers.Add<GzipCompressionProvider>();
        });
        AddControllers(services);
        AddAuthentication(services, session);
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(swagger => swagger.SwaggerDoc("v1", new() { Title = "Meezan API", Version = "v1" }));
    }

    /// <summary>
    /// Set here and not in a settings file, so no environment can forget it. FusionCache prints its keys, and Entity Framework prints
    /// a refused save with the values of the row; our own code logs what went wrong without them.
    /// </summary>
    private static void KeepUsersOutOfLogs(ILoggingBuilder logging) => logging
        .AddFilter("ZiggyCreatures", LogLevel.Warning)
        .AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning)
        .AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning)
        .AddFilter("Microsoft.EntityFrameworkCore.Update", LogLevel.None);

    private static void AddControllers(IServiceCollection services)
    {
        services.ConfigureHttpJsonOptions(options => UseContractJson(options.SerializerOptions));
        services.AddControllers(options => options.Filters.Add<DetailsFilter>())
            .ConfigureApplicationPartManager(parts =>
            {
                foreach (var provider in parts.FeatureProviders.OfType<ControllerFeatureProvider>().ToList()) parts.FeatureProviders.Remove(provider);
                parts.FeatureProviders.Add(new V1ControllersOnly(isV1: true));
            })
            .AddJsonOptions(options => UseContractJson(options.JsonSerializerOptions));

        // Bodies are checked by the validators, which answer in the user's language.
        services.Configure<MvcOptions>(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = context => new ObjectResult(ErrorReplies.Of(context.HttpContext, StatusCodes.Status400BadRequest)) { StatusCode = StatusCodes.Status400BadRequest };
        });
    }

    /// <summary>As the contract says: camelCase, enums as text, and nothing for a missing value.</summary>
    public static void UseContractJson(JsonSerializerOptions json)
    {
        json.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        json.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        json.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
        json.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false));
    }

    private static void AddAuthentication(IServiceCollection services, SessionSettings session)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(jwt =>
        {
            jwt.MapInboundClaims = false;
            jwt.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = SessionSettings.Issuer,
                ValidAudience = SessionSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(session.KeyBytes()),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                NameClaimType = "sub",
                RoleClaimType = "role",
            };
        });
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<TimeProvider>((jwt, time) =>
            jwt.TokenValidationParameters.LifetimeValidator = (from, until, _, _) => IsCurrent(from, until, time.GetUtcNow().UtcDateTime));
        services.AddAuthorization();
    }

    private static bool IsCurrent(DateTime? from, DateTime? until, DateTime now) => from - ClockSkew <= now && now < until + ClockSkew;

    private static void UsePipeline(WebApplication app, bool isLocal)
    {
        app.UseMiddleware<LanguageMiddleware>();
        app.UseMiddleware<ErrorMiddleware>();
        app.UseResponseCompression();
        app.UseStatusCodePages(context => ErrorReplies.WriteAsync(context.HttpContext, context.HttpContext.Response.StatusCode));
        app.Use((http, next) =>
        {
            http.Response.Headers.XContentTypeOptions = "nosniff";
            return next(http);
        });
        if (isLocal)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseRouting();
        if (isLocal) app.UseCors(LocalOrigins);
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseOutputCache();
        app.MapControllers();
    }
}
