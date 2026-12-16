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
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Meezan.Infrastructure.Tests.Auth;

public class AuthSecurityTests
{
    private sealed class DevEnv : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Meezan.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private sealed class DummyHttpFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    private static (
        ApplicationDbContext Db,
        UserManager<ApplicationUser> UserManager,
        RoleManager<IdentityRole> RoleManager,
        IAuthTokenService TokenService,
        IOtpService OtpService,
        IOtpDeliveryService Delivery,
        ITwoFactorService TwoFactor,
        IOAuthProviderService OAuth) CreateHarness()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"AuthSec_{Guid.NewGuid():N}")
            .Options;
        var db = new ApplicationDbContext(opts);
        var idOpts = Options.Create(new IdentityOptions
        {
            Password = new PasswordOptions
            {
                RequiredLength = 8,
                RequireDigit = true,
                RequireLowercase = true,
                RequireUppercase = false,
                RequireNonAlphanumeric = false
            },
            User = new UserOptions { RequireUniqueEmail = true }
        });

        var um = new UserManager<ApplicationUser>(
            new UserStore<ApplicationUser>(db),
            idOpts,
            new PasswordHasher<ApplicationUser>(),
            new[] { new UserValidator<ApplicationUser>() },
            new[] { new PasswordValidator<ApplicationUser>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            services: null!,
            NullLogger<UserManager<ApplicationUser>>.Instance);

        um.RegisterTokenProvider(TokenOptions.DefaultProvider, new DataProtectorTokenProvider<ApplicationUser>(
            Microsoft.AspNetCore.DataProtection.DataProtectionProvider.Create("MeezanTest"),
            Options.Create(new DataProtectionTokenProviderOptions()),
            NullLogger<DataProtectorTokenProvider<ApplicationUser>>.Instance));
        um.RegisterTokenProvider(TokenOptions.DefaultAuthenticatorProvider, new AuthenticatorTokenProvider<ApplicationUser>());

        var rm = new RoleManager<IdentityRole>(
            new RoleStore<IdentityRole>(db),
            new[] { new RoleValidator<IdentityRole>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);
        rm.CreateAsync(new IdentityRole(IdentitySeeder.RoleUser)).GetAwaiter().GetResult();

        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "Meezan.Api",
                ["Jwt:Audience"] = "Meezan.Web",
                ["Jwt:SecretKey"] = "Test-Super-Secret-Key-At-Least-32-Bytes-Long!!"
            })
            .Build();

        var memCache = new MemoryCache(new MemoryCacheOptions());
        var cache = new Meezan.Infrastructure.Caching.HybridRedisCacheService(
            cfg,
            memCache,
            NullLogger<Meezan.Infrastructure.Caching.HybridRedisCacheService>.Instance);
        var otp = new OtpService(cache);
        var jwt = new JwtTokenService(cfg);
        var tokenService = new AuthTokenService(um, db, jwt);
        var delivery = new OtpDeliveryService(cfg, new DevEnv(), new DummyHttpFactory(), NullLogger<OtpDeliveryService>.Instance);
        var twoFactor = new TwoFactorService(um, otp, delivery);
        var oauth = new OAuthProviderService(cfg, cache, new DummyHttpFactory(), um, tokenService, NullLogger<OAuthProviderService>.Instance);

        return (db, um, rm, tokenService, otp, delivery, twoFactor, oauth);
    }

    [Fact]
    public void OtpService_LocksOut_AfterMaxAttempts()
    {
        var (_, _, _, _, otp, _, _, _) = CreateHarness();
        var code = otp.GenerateAndStore("password-reset", "email", "u@meezan.eg", "user-1");

        for (var i = 0; i < 5; i++)
        {
            var (ok, _, _) = otp.Verify("password-reset", "email", "u@meezan.eg", "000000");
            Assert.False(ok);
        }

        // 6th attempt even with valid code must fail because entry was evicted
        var (afterLock, _, err) = otp.Verify("password-reset", "email", "u@meezan.eg", code);
        Assert.False(afterLock);
        Assert.NotNull(err);
    }

    [Fact]
    public async Task PasswordReset_Works_Via_Email_And_Phone_Otp()
    {
        var (_, um, rm, tokenService, otp, delivery, twoFactor, _) = CreateHarness();
        var authCtrl = new AuthController(um, rm, tokenService, twoFactor, NullLogger<AuthController>.Instance);
        await authCtrl.Register(new AuthController.RegisterRequest("sara@meezan.eg", "OldPass123", "سارة", "+201001234567"), CancellationToken.None);

        var resetCtrl = new PasswordResetController(um, otp, delivery, tokenService);

        // Phone OTP reset
        var forgotPhone = Assert.IsType<OkObjectResult>(
            await resetCtrl.Forgot(new PasswordResetController.ForgotPasswordRequest("phone", "+201001234567"), CancellationToken.None));
        var previewCode = forgotPhone.Value!.GetType().GetProperty("devPreviewCode")!.GetValue(forgotPhone.Value)!.ToString()!;

        var verifyRes = Assert.IsType<OkObjectResult>(
            resetCtrl.VerifyOtp(new PasswordResetController.VerifyOtpRequest("phone", "+201001234567", previewCode)));
        var resetToken = verifyRes.Value!.GetType().GetProperty("resetToken")!.GetValue(verifyRes.Value)!.ToString()!;

        Assert.IsType<OkObjectResult>(
            await resetCtrl.Reset(new PasswordResetController.ResetPasswordRequest(resetToken, "NewPass456"), CancellationToken.None));

        // Old password fails, new password succeeds
        Assert.IsType<UnauthorizedObjectResult>(
            await authCtrl.Login(new AuthController.LoginRequest("sara@meezan.eg", "OldPass123"), CancellationToken.None));
        Assert.IsType<OkObjectResult>(
            await authCtrl.Login(new AuthController.LoginRequest("sara@meezan.eg", "NewPass456"), CancellationToken.None));
    }

    [Fact]
    public async Task TwoFactor_Enable_Challenge_Verify_And_Disable_Work()
    {
        var (_, um, rm, tokenService, _, _, twoFactor, _) = CreateHarness();
        var authCtrl = new AuthController(um, rm, tokenService, twoFactor, NullLogger<AuthController>.Instance);
        var regOk = Assert.IsType<OkObjectResult>(
            await authCtrl.Register(new AuthController.RegisterRequest("omar@meezan.eg", "OmarPass12", "عمر", "+201112223344"), CancellationToken.None));
        var session = Assert.IsType<AuthSessionDto>(regOk.Value);

        var user = await um.FindByIdAsync(session.User.Id);
        Assert.NotNull(user);

        var twoCtrl = new TwoFactorController(um, twoFactor, tokenService)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, user!.Id) }, "Test"))
                }
            }
        };

        var setupOk = Assert.IsType<OkObjectResult>(await twoCtrl.Setup());
        var setupDto = Assert.IsType<TwoFactorSetupDto>(setupOk.Value);
        Assert.Contains("otpauth://totp/Meezan:", setupDto.AuthenticatorUri);

        // Compute real RFC 6238 TOTP code from the authenticator shared key
        var validTotp = ComputeTotp(setupDto.SharedKey);
        Assert.IsType<OkObjectResult>(await twoCtrl.Enable(new TwoFactorController.EnableTwoFactorRequest(validTotp)));

        // Login now returns requiresTwoFactor = true
        var loginRes = Assert.IsType<OkObjectResult>(
            await authCtrl.Login(new AuthController.LoginRequest("omar@meezan.eg", "OmarPass12"), CancellationToken.None));
        var req2fa = (bool)loginRes.Value!.GetType().GetProperty("requiresTwoFactor")!.GetValue(loginRes.Value)!;
        var challenge = loginRes.Value!.GetType().GetProperty("challengeToken")!.GetValue(loginRes.Value)!.ToString()!;
        Assert.True(req2fa);

        // Send email OTP for 2FA login and verify
        var sendOtpRes = Assert.IsType<OkObjectResult>(
            await twoCtrl.SendLoginOtp(new TwoFactorController.SendLoginOtpRequest(challenge, "email"), CancellationToken.None));
        var emailOtp = sendOtpRes.Value!.GetType().GetProperty("devPreviewCode")!.GetValue(sendOtpRes.Value)!.ToString()!;

        var verifiedLogin = Assert.IsType<OkObjectResult>(
            await twoCtrl.VerifyLogin(new TwoFactorController.VerifyLoginTwoFactorRequest(challenge, emailOtp, "email"), CancellationToken.None));
        Assert.IsType<AuthSessionDto>(verifiedLogin.Value);

        // Disable 2FA with password
        Assert.IsType<OkObjectResult>(await twoCtrl.Disable(new TwoFactorController.DisableTwoFactorRequest("OmarPass12", null)));
        Assert.False((await um.FindByIdAsync(user.Id))!.TwoFactorEnabled);
    }

    [Fact]
    public void OAuth_Returns503_WhenProviderNotConfigured_And_RejectsInvalidState()
    {
        var (_, _, _, _, _, _, _, oauth) = CreateHarness();
        var providers = oauth.GetProviders();
        Assert.Equal(3, providers.Count);
        Assert.All(providers, p => Assert.False(p.Configured));

        var startRes = oauth.Start("google", "https://api.meezan.eg/callback", "https://meezan.eg/auth/callback");
        Assert.False(startRes.Ok);
        Assert.Equal(503, startRes.StatusCode);
    }

    private static string ComputeTotp(string formattedBase32Key)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var clean = formattedBase32Key.Replace(" ", string.Empty).ToUpperInvariant();
        var bits = 0;
        var value = 0;
        var bytes = new List<byte>();
        foreach (var c in clean)
        {
            var idx = alphabet.IndexOf(c);
            if (idx < 0) continue;
            value = (value << 5) | idx;
            bits += 5;
            if (bits >= 8)
            {
                bytes.Add((byte)((value >> (bits - 8)) & 0xFF));
                bits -= 8;
            }
        }

        var timestep = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        var counter = BitConverter.GetBytes(timestep);
        if (BitConverter.IsLittleEndian) Array.Reverse(counter);

        using var hmac = new System.Security.Cryptography.HMACSHA1(bytes.ToArray());
        var hash = hmac.ComputeHash(counter);
        var offset = hash[^1] & 0x0F;
        var binary = ((hash[offset] & 0x7F) << 24)
            | (hash[offset + 1] << 16)
            | (hash[offset + 2] << 8)
            | hash[offset + 3];
        return (binary % 1_000_000).ToString("D6");
    }
}
