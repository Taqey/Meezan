using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Interfaces.Repositories.Profile;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;
using Meezan.Infrastructure.Identity;
using Meezan.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Meezan.WebApi.Contracts.Auth;
using Meezan.WebApi.Contracts.Me;
using Meezan.WebApi.Controllers.Public;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace Meezan.Infrastructure.Tests.Auth;

public class AuthFlowTests
{
    private static (ApplicationDbContext Db, UserManager<ApplicationUser> UserManager, RoleManager<IdentityRole> RoleManager, IJwtTokenService Jwt, IMemoryCache Cache, IAuthTokenService TokenService, IOtpService OtpService, IOtpDeliveryService OtpDeliveryService, ITwoFactorService TwoFactorService) CreateHarness()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"AuthFlowTests_{Guid.NewGuid():N}")
            .Options;

        var db = new ApplicationDbContext(opts);
        var userStore = new UserStore<ApplicationUser>(db);
        var roleStore = new RoleStore<IdentityRole>(db);

        var idOpts = Options.Create(new IdentityOptions
        {
            Password = new PasswordOptions { RequiredLength = 8, RequireDigit = true, RequireLowercase = true, RequireUppercase = false, RequireNonAlphanumeric = false },
            User = new UserOptions { RequireUniqueEmail = true }
        });

        var userManager = new UserManager<ApplicationUser>(
            userStore,
            idOpts,
            new PasswordHasher<ApplicationUser>(),
            new[] { new UserValidator<ApplicationUser>() },
            new[] { new PasswordValidator<ApplicationUser>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            services: null!,
            NullLogger<UserManager<ApplicationUser>>.Instance);

        var roleManager = new RoleManager<IdentityRole>(
            roleStore,
            new[] { new RoleValidator<IdentityRole>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);

        roleManager.CreateAsync(new IdentityRole(IdentitySeeder.RoleUser)).GetAwaiter().GetResult();
        roleManager.CreateAsync(new IdentityRole(IdentitySeeder.RoleAdmin)).GetAwaiter().GetResult();

        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "Meezan.Api",
                ["Jwt:Audience"] = "Meezan.Web",
                ["Jwt:SecretKey"] = "Test-Super-Secret-Key-At-Least-32-Bytes-Long!!",
                ["Jwt:AccessTokenMinutes"] = "30",
                ["Jwt:RefreshTokenDays"] = "14"
            })
            .Build();

        var jwt = new JwtTokenService(cfg);
        var memCache = new MemoryCache(new MemoryCacheOptions());
        var cache = new Meezan.Infrastructure.Caching.HybridRedisCacheService(
            cfg,
            memCache,
            NullLogger<Meezan.Infrastructure.Caching.HybridRedisCacheService>.Instance);
        var otp = new OtpService(cache);
        var tokenService = new AuthTokenService(userManager, db, jwt);
        var delivery = new OtpDeliveryService(cfg, new TestHostEnv(), new DummyHttpClientFactory(), NullLogger<OtpDeliveryService>.Instance);
        var twoFactor = new TwoFactorService(userManager, otp, delivery);

        return (db, userManager, roleManager, jwt, memCache, tokenService, otp, delivery, twoFactor);
    }

    private sealed class TestHostEnv : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Meezan.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = new Microsoft.Extensions.FileProviders.NullFileProvider();
    }

    private sealed class DummyHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    [Fact]
    public async Task Register_Login_RefreshRotation_ReuseRevocation_And_Logout_WorkEndToEnd()
    {
        var (db, um, rm, _, _, tokenService, otp, delivery, twoFactor) = CreateHarness();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IIdentityAuthService>(new IdentityAuthService(um, rm, tokenService, twoFactor, otp, delivery, NullLogger<IdentityAuthService>.Instance));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Meezan.Application.DependencyInjection).Assembly));
        using var sp = services.BuildServiceProvider();
        var ctrl = new AuthController(sp.GetRequiredService<IMediator>(), NullLogger<AuthController>.Instance);

        // 1. Register
        var regRes = await ctrl.Register(new RegisterRequest("ali@example.com", "Meezan123", "علي محمد"), CancellationToken.None);
        var okReg = Assert.IsType<OkObjectResult>(regRes.Result);
        var regEnvelope = Assert.IsType<Meezan.WebApi.Contracts.Common.ApiHttpResponse<AuthSessionResultDto>>(okReg.Value);
        var refresh1 = regEnvelope.Data!.RefreshToken;

        // 2. Refresh -> rotates refresh1 to refresh2
        var refRes = await ctrl.Refresh(new RefreshRequest(refresh1), CancellationToken.None);
        var okRef = Assert.IsType<OkObjectResult>(refRes.Result);
        var refEnvelope = Assert.IsType<Meezan.WebApi.Contracts.Common.ApiHttpResponse<AuthSessionResultDto>>(okRef.Value);
        var refresh2 = refEnvelope.Data!.RefreshToken;
        Assert.NotEqual(refresh1, refresh2);

        // 3. Reuse detection: replaying revoked refresh1 revokes refresh2 as well!
        var reuseRes = await ctrl.Refresh(new RefreshRequest(refresh1), CancellationToken.None);
        var reuseObj = Assert.IsType<ObjectResult>(reuseRes.Result);
        Assert.Equal(401, reuseObj.StatusCode);

        var refresh2AfterReuse = await ctrl.Refresh(new RefreshRequest(refresh2), CancellationToken.None);
        var reuse2Obj = Assert.IsType<ObjectResult>(refresh2AfterReuse.Result);
        Assert.Equal(401, reuse2Obj.StatusCode);

        // 4. Login issues fresh token and Logout revokes it
        var loginRes = await ctrl.Login(new LoginRequest("ali@example.com", "Meezan123"), CancellationToken.None);
        var okLogin = Assert.IsType<OkObjectResult>(loginRes.Result);
        var loginEnvelope = Assert.IsType<Meezan.WebApi.Contracts.Common.ApiHttpResponse<LoginOutcomeDto>>(okLogin.Value);
        var refresh3 = loginEnvelope.Data!.Session!.RefreshToken;

        var logoutRes = await ctrl.Logout(new LogoutRequest(refresh3), CancellationToken.None);
        var okLogout = Assert.IsType<OkObjectResult>(logoutRes.Result);
        Assert.IsType<Meezan.WebApi.Contracts.Common.ApiHttpMessageResponse>(okLogout.Value);

        var afterLogout = await ctrl.Refresh(new RefreshRequest(refresh3), CancellationToken.None);
        var afterLogoutObj = Assert.IsType<ObjectResult>(afterLogout.Result);
        Assert.Equal(401, afterLogoutObj.StatusCode);
    }

    private sealed class StubUserProfileReadQuery : Meezan.Application.Common.Interfaces.Queries.Profile.IUserProfileReadQuery
    {
        private readonly ApplicationDbContext _db;
        public StubUserProfileReadQuery(ApplicationDbContext db) => _db = db;

        public async Task<Meezan.Application.Common.Interfaces.Queries.Profile.UserProfileDto> GetProfileAsync(string userId, CancellationToken ct = default)
        {
            var p = await _db.UserFinancialProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
            return p is null
                ? new Meezan.Application.Common.Interfaces.Queries.Profile.UserProfileDto(false, "{}", "[]", "[]", null)
                : new Meezan.Application.Common.Interfaces.Queries.Profile.UserProfileDto(true, p.ProfileJson, p.FavoritesJson, p.CompletedLessonsJson, p.UpdatedAtUtc);
        }

        public async Task<IReadOnlyList<Meezan.Application.Common.Interfaces.Queries.Profile.UserHoldingDto>> GetHoldingsAsync(string userId, CancellationToken ct = default)
        {
            return await _db.UserPortfolioHoldings.AsNoTracking()
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.CurrentValueEgp)
                .Select(h => new Meezan.Application.Common.Interfaces.Queries.Profile.UserHoldingDto(h.Id, h.UserId, h.Bucket, h.AssetName, h.CurrentValueEgp, h.Notes, h.UpdatedAtUtc))
                .ToListAsync(ct);
        }
    }

    private sealed class StubCurrentUser : ICurrentUser
    {
        public string? UserId { get; set; }
        public string? UserName => UserId;
        public bool IsAuthenticated => !string.IsNullOrWhiteSpace(UserId);
    }

    [Fact]
    public async Task MeController_IsolatesHoldingsPerUser_PreventingIDOR()
    {
        var (db, _, _, _, _, _, _, _, _) = CreateHarness();
        var readQuery = new StubUserProfileReadQuery(db);
        var repo = new Meezan.Infrastructure.Persistence.Repositories.Profile.UserProfileRepository(db);
        var uow = new Meezan.Infrastructure.Persistence.Repositories.Common.UnitOfWork(db);
        var currentUser = new StubCurrentUser();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ICurrentUser>(currentUser);
        services.AddSingleton<IUserProfileReadQuery>(readQuery);
        services.AddSingleton<IUserProfileRepository>(repo);
        services.AddSingleton<IUnitOfWork>(uow);
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Meezan.Application.DependencyInjection).Assembly));
        using var sp = services.BuildServiceProvider();
        var mediator = sp.GetRequiredService<IMediator>();

        var userCtrl = new MeController(mediator, NullLogger<MeController>.Instance);

        currentUser.UserId = "user-A";
        var created = await userCtrl.CreateHolding(new HoldingRequest("gold", "صندوق ذهب", 50000m, null), CancellationToken.None);
        var okCreated = Assert.IsType<OkObjectResult>(created.Result);
        var createdEnvelope = Assert.IsType<Meezan.WebApi.Contracts.Common.ApiHttpResponse<Meezan.Application.Common.Interfaces.Queries.Profile.UserHoldingDto>>(okCreated.Value);
        var holdingId = createdEnvelope.Data!.Id;

        // User B cannot update or delete User A's holding
        currentUser.UserId = "user-B";
        var updateByB = await userCtrl.UpdateHolding(holdingId, new HoldingRequest("gold", "تعديل غير مصرح", 1m, null), CancellationToken.None);
        Assert.IsType<NotFoundObjectResult>(updateByB.Result);

        var deleteByB = await userCtrl.DeleteHolding(holdingId, CancellationToken.None);
        Assert.IsType<NotFoundObjectResult>(deleteByB.Result);

        // User A still has the untouched holding
        currentUser.UserId = "user-A";
        var listA = Assert.IsType<OkObjectResult>((await userCtrl.GetHoldings(CancellationToken.None)).Result);
        var listEnvelope = Assert.IsType<Meezan.WebApi.Contracts.Common.ApiHttpResponse<Meezan.Application.Common.Models.Dto.PaginationDto<Meezan.Application.Common.Interfaces.Queries.Profile.UserHoldingDto>>>(listA.Value);
        Assert.Single(listEnvelope.Data!.Items);
    }
}
