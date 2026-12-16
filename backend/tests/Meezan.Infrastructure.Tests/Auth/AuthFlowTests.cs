using Meezan.WebApi.Contracts.Auth;
using Meezan.WebApi.Contracts.Me;
using Meezan.WebApi.Contracts.PasswordReset;
using Meezan.WebApi.Contracts.TwoFactor;
using System.Security.Claims;
using Meezan.Infrastructure.Identity;
using Meezan.Infrastructure.Persistence;
using Meezan.WebApi.Auth;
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

namespace Meezan.Infrastructure.Tests.Auth;

public class AuthFlowTests
{
    private static (ApplicationDbContext Db, UserManager<ApplicationUser> UserManager, RoleManager<IdentityRole> RoleManager, IJwtTokenService Jwt, IMemoryCache Cache, IAuthTokenService TokenService, IOtpService OtpService, ITwoFactorService TwoFactorService) CreateHarness()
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

        return (db, userManager, roleManager, jwt, memCache, tokenService, otp, twoFactor);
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
        var (db, um, rm, _, _, tokenService, _, twoFactor) = CreateHarness();
        var ctrl = new AuthController(um, rm, tokenService, twoFactor, NullLogger<AuthController>.Instance);

        // 1. Register
        var regRes = await ctrl.Register(new RegisterRequest("ali@meezan.eg", "Meezan123", "علي محمد"), CancellationToken.None);
        var okReg = Assert.IsType<OkObjectResult>(regRes);
        var session1 = Assert.IsType<AuthSessionDto>(okReg.Value);
        var refresh1 = session1.RefreshToken;

        // 2. Refresh -> rotates refresh1 to refresh2
        var refRes = await ctrl.Refresh(new RefreshRequest(refresh1), CancellationToken.None);
        var okRef = Assert.IsType<OkObjectResult>(refRes);
        var session2 = Assert.IsType<AuthSessionDto>(okRef.Value);
        var refresh2 = session2.RefreshToken;
        Assert.NotEqual(refresh1, refresh2);

        // 3. Reuse detection: replaying revoked refresh1 revokes refresh2 as well!
        var reuseRes = await ctrl.Refresh(new RefreshRequest(refresh1), CancellationToken.None);
        Assert.IsType<UnauthorizedObjectResult>(reuseRes);

        var refresh2AfterReuse = await ctrl.Refresh(new RefreshRequest(refresh2), CancellationToken.None);
        Assert.IsType<UnauthorizedObjectResult>(refresh2AfterReuse);

        // 4. Login issues fresh token and Logout revokes it
        var loginRes = await ctrl.Login(new LoginRequest("ali@meezan.eg", "Meezan123"), CancellationToken.None);
        var okLogin = Assert.IsType<OkObjectResult>(loginRes);
        var session3 = Assert.IsType<AuthSessionDto>(okLogin.Value);
        var refresh3 = session3.RefreshToken;

        var logoutRes = await ctrl.Logout(new LogoutRequest(refresh3), CancellationToken.None);
        Assert.IsType<NoContentResult>(logoutRes);

        var afterLogout = await ctrl.Refresh(new RefreshRequest(refresh3), CancellationToken.None);
        Assert.IsType<UnauthorizedObjectResult>(afterLogout);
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

    [Fact]
    public async Task MeController_IsolatesHoldingsPerUser_PreventingIDOR()
    {
        var (db, _, _, _, _, _, _, _) = CreateHarness();
        var readQuery = new StubUserProfileReadQuery(db);
        var repo = new Meezan.Infrastructure.Persistence.Repositories.Profile.UserProfileRepository(db);
        var uow = new Meezan.Infrastructure.Persistence.Repositories.Common.UnitOfWork(db);

        var userACtrl = new MeController(readQuery, repo, uow)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "user-A") }, "Test"))
                }
            }
        };

        var userBCtrl = new MeController(readQuery, repo, uow)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "user-B") }, "Test"))
                }
            }
        };

        var created = await userACtrl.CreateHolding(new HoldingRequest("gold", "صندوق ذهب", 50000m, null), CancellationToken.None);
        var okCreated = Assert.IsType<OkObjectResult>(created);
        var holdingId = (int)okCreated.Value!.GetType().GetProperty("Id")!.GetValue(okCreated.Value)!;

        // User B cannot update or delete User A's holding
        var updateByB = await userBCtrl.UpdateHolding(holdingId, new HoldingRequest("gold", "تعديل غير مصرح", 1m, null), CancellationToken.None);
        Assert.IsType<NotFoundResult>(updateByB);

        var deleteByB = await userBCtrl.DeleteHolding(holdingId, CancellationToken.None);
        Assert.IsType<NotFoundResult>(deleteByB);

        // User A still has the untouched holding
        var listA = Assert.IsType<OkObjectResult>(await userACtrl.GetHoldings(CancellationToken.None));
        var itemsA = Assert.IsAssignableFrom<IEnumerable<Meezan.Application.Common.Interfaces.Queries.Profile.UserHoldingDto>>(listA.Value);
        Assert.Single(itemsA);
    }
}
