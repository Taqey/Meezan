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
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Meezan.Infrastructure.Tests.Auth;

public class AuthFlowTests
{
    private static (ApplicationDbContext Db, UserManager<ApplicationUser> UserManager, RoleManager<IdentityRole> RoleManager, IJwtTokenService Jwt) CreateHarness()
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

        return (db, userManager, roleManager, new JwtTokenService(cfg));
    }

    [Fact]
    public async Task Register_Login_RefreshRotation_ReuseRevocation_And_Logout_WorkEndToEnd()
    {
        var (db, um, _, jwt) = CreateHarness();
        var ctrl = new AuthController(um, db, jwt);

        // 1. Register
        var regRes = await ctrl.Register(new AuthController.RegisterRequest("ali@meezan.eg", "Meezan123", "علي محمد"), CancellationToken.None);
        var okReg = Assert.IsType<OkObjectResult>(regRes);
        var refresh1 = okReg.Value!.GetType().GetProperty("refreshToken")!.GetValue(okReg.Value)!.ToString()!;

        // 2. Refresh -> rotates refresh1 to refresh2
        var refRes = await ctrl.Refresh(new AuthController.RefreshRequest(refresh1), CancellationToken.None);
        var okRef = Assert.IsType<OkObjectResult>(refRes);
        var refresh2 = okRef.Value!.GetType().GetProperty("refreshToken")!.GetValue(okRef.Value)!.ToString()!;
        Assert.NotEqual(refresh1, refresh2);

        // 3. Reuse detection: replaying revoked refresh1 revokes refresh2 as well!
        var reuseRes = await ctrl.Refresh(new AuthController.RefreshRequest(refresh1), CancellationToken.None);
        Assert.IsType<UnauthorizedObjectResult>(reuseRes);

        var refresh2AfterReuse = await ctrl.Refresh(new AuthController.RefreshRequest(refresh2), CancellationToken.None);
        Assert.IsType<UnauthorizedObjectResult>(refresh2AfterReuse);

        // 4. Login issues fresh token and Logout revokes it
        var loginRes = await ctrl.Login(new AuthController.LoginRequest("ali@meezan.eg", "Meezan123"), CancellationToken.None);
        var okLogin = Assert.IsType<OkObjectResult>(loginRes);
        var refresh3 = okLogin.Value!.GetType().GetProperty("refreshToken")!.GetValue(okLogin.Value)!.ToString()!;

        var logoutRes = await ctrl.Logout(new AuthController.LogoutRequest(refresh3), CancellationToken.None);
        Assert.IsType<NoContentResult>(logoutRes);

        var afterLogout = await ctrl.Refresh(new AuthController.RefreshRequest(refresh3), CancellationToken.None);
        Assert.IsType<UnauthorizedObjectResult>(afterLogout);
    }

    [Fact]
    public async Task MeController_IsolatesHoldingsPerUser_PreventingIDOR()
    {
        var (db, _, _, _) = CreateHarness();

        var userACtrl = new MeController(db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "user-A") }, "Test"))
                }
            }
        };

        var userBCtrl = new MeController(db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "user-B") }, "Test"))
                }
            }
        };

        var created = await userACtrl.CreateHolding(new MeController.HoldingRequest("gold", "صندوق ذهب", 50000m, null), CancellationToken.None);
        var okCreated = Assert.IsType<OkObjectResult>(created);
        var holdingId = (int)okCreated.Value!.GetType().GetProperty("Id")!.GetValue(okCreated.Value)!;

        // User B cannot update or delete User A's holding
        var updateByB = await userBCtrl.UpdateHolding(holdingId, new MeController.HoldingRequest("gold", "تعديل غير مصرح", 1m, null), CancellationToken.None);
        Assert.IsType<NotFoundResult>(updateByB);

        var deleteByB = await userBCtrl.DeleteHolding(holdingId, CancellationToken.None);
        Assert.IsType<NotFoundResult>(deleteByB);

        // User A still has the untouched holding
        var listA = Assert.IsType<OkObjectResult>(await userACtrl.GetHoldings(CancellationToken.None));
        var itemsA = Assert.IsAssignableFrom<IEnumerable<Meezan.Domain.Entities.UserPortfolioHolding>>(listA.Value);
        Assert.Single(itemsA);
    }
}
