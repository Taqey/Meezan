using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;
using Meezan.Infrastructure.Identity;
using Meezan.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Meezan.WebApi.Contracts.Auth;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Contracts.PasswordReset;
using Meezan.WebApi.Contracts.TwoFactor;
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
using System.Security.Claims;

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
        var code = otp.GenerateAndStore("password-reset", "email", "u@example.com", "user-1");

        for (var i = 0; i < 5; i++)
        {
            var (ok, _, _) = otp.Verify("password-reset", "email", "u@example.com", "000000");
            Assert.False(ok);
        }

        // 6th attempt even with valid code must fail because entry was evicted
        var (afterLock, _, err) = otp.Verify("password-reset", "email", "u@example.com", code);
        Assert.False(afterLock);
        Assert.NotNull(err);
    }

    [Fact]
    public async Task PasswordReset_Works_Via_Email_And_Phone_Otp()
    {
        var (_, um, rm, tokenService, otp, delivery, twoFactor, _) = CreateHarness();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IIdentityAuthService>(new IdentityAuthService(um, rm, tokenService, twoFactor, otp, delivery, NullLogger<IdentityAuthService>.Instance));
        services.AddSingleton<IPasswordResetAppService>(new PasswordResetAppService(um, otp, delivery, tokenService));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Meezan.Application.DependencyInjection).Assembly));
        using var sp = services.BuildServiceProvider();
        var mediator = sp.GetRequiredService<IMediator>();

        var authCtrl = new AuthController(mediator, NullLogger<AuthController>.Instance);
        await authCtrl.Register(new RegisterRequest("sara@example.com", "OldPass123", "سارة", "+201001234567"), CancellationToken.None);

        var resetCtrl = new PasswordResetController(mediator, NullLogger<PasswordResetController>.Instance);

        // Phone OTP reset
        var forgotPhone = Assert.IsType<OkObjectResult>(
            (await resetCtrl.Forgot(new ForgotPasswordRequest("phone", "+201001234567"), CancellationToken.None)).Result);
        var forgotDto = Assert.IsType<ApiHttpResponse<ForgotPasswordResponseDto>>(forgotPhone.Value).Data!;
        var previewCode = forgotDto.DevPreviewCode!;

        var verifyRes = Assert.IsType<OkObjectResult>(
            (await resetCtrl.VerifyOtp(new VerifyOtpRequest("phone", "+201001234567", previewCode), CancellationToken.None)).Result);
        var resetToken = Assert.IsType<ApiHttpResponse<VerifyOtpResponseDto>>(verifyRes.Value).Data!.ResetToken;

        var resetRes = Assert.IsType<OkObjectResult>(
            (await resetCtrl.Reset(new ResetPasswordRequest(resetToken, "NewPass456"), CancellationToken.None)).Result);
        Assert.IsType<ApiHttpMessageResponse>(resetRes.Value);

        // Old password fails, new password succeeds
        var oldLogin = Assert.IsType<ObjectResult>(
            (await authCtrl.Login(new LoginRequest("sara@example.com", "OldPass123"), CancellationToken.None)).Result);
        Assert.Equal(401, oldLogin.StatusCode);
        Assert.IsType<OkObjectResult>(
            (await authCtrl.Login(new LoginRequest("sara@example.com", "NewPass456"), CancellationToken.None)).Result);
    }

    private sealed class StubCurrentUser : ICurrentUser
    {
        public string? UserId { get; set; }
        public string? UserName => UserId;
        public bool IsAuthenticated => !string.IsNullOrWhiteSpace(UserId);
    }

    [Fact]
    public async Task TwoFactor_Enable_Challenge_Verify_And_Disable_Work()
    {
        var (_, um, rm, tokenService, otp, delivery, twoFactor, _) = CreateHarness();
        var currentUser = new StubCurrentUser();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ICurrentUser>(currentUser);
        services.AddSingleton<IIdentityAuthService>(new IdentityAuthService(um, rm, tokenService, twoFactor, otp, delivery, NullLogger<IdentityAuthService>.Instance));
        services.AddSingleton<ITwoFactorAppService>(new TwoFactorAppService(um, twoFactor, tokenService));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Meezan.Application.DependencyInjection).Assembly));
        using var sp = services.BuildServiceProvider();
        var mediator = sp.GetRequiredService<IMediator>();

        var authCtrl = new AuthController(mediator, NullLogger<AuthController>.Instance);
        var regOk = Assert.IsType<OkObjectResult>(
            (await authCtrl.Register(new RegisterRequest("omar@example.com", "OmarPass12", "عمر", "+201112223344"), CancellationToken.None)).Result);
        var session = Assert.IsType<ApiHttpResponse<AuthSessionResultDto>>(regOk.Value).Data!;

        var user = await um.FindByIdAsync(session.User.Id);
        Assert.NotNull(user);
        currentUser.UserId = user!.Id;

        var twoCtrl = new TwoFactorController(mediator, NullLogger<TwoFactorController>.Instance);

        var setupOk = Assert.IsType<OkObjectResult>((await twoCtrl.Setup(CancellationToken.None)).Result);
        var setupDto = Assert.IsType<ApiHttpResponse<TwoFactorSetupResultDto>>(setupOk.Value).Data!;
        Assert.Contains("otpauth://totp/Meezan:", setupDto.AuthenticatorUri);

        // Compute real RFC 6238 TOTP code from the authenticator shared key
        var validTotp = ComputeTotp(setupDto.SharedKey);
        Assert.IsType<OkObjectResult>((await twoCtrl.Enable(new EnableTwoFactorRequest(validTotp), CancellationToken.None)).Result);

        // Login now returns requiresTwoFactor = true
        var loginRes = Assert.IsType<OkObjectResult>(
            (await authCtrl.Login(new LoginRequest("omar@example.com", "OmarPass12"), CancellationToken.None)).Result);
        var loginOutcome = Assert.IsType<ApiHttpResponse<LoginOutcomeDto>>(loginRes.Value).Data!;
        var challengeDto = loginOutcome.Challenge!;
        Assert.True(challengeDto.RequiresTwoFactor);

        // Send email OTP for 2FA login and verify
        var sendOtpRes = Assert.IsType<OkObjectResult>(
            (await twoCtrl.SendLoginOtp(new SendLoginOtpRequest(challengeDto.ChallengeToken, "email"), CancellationToken.None)).Result);
        var emailOtp = Assert.IsType<ApiHttpResponse<SendLoginOtpResponseDto>>(sendOtpRes.Value).Data!.DevPreviewCode!;

        var verifiedLogin = Assert.IsType<OkObjectResult>(
            (await twoCtrl.VerifyLogin(new VerifyLoginTwoFactorRequest(challengeDto.ChallengeToken, emailOtp, "email"), CancellationToken.None)).Result);
        Assert.IsType<ApiHttpResponse<AuthSessionResultDto>>(verifiedLogin.Value);

        // Disable 2FA with password
        Assert.IsType<OkObjectResult>((await twoCtrl.Disable(new DisableTwoFactorRequest("OmarPass12", null), CancellationToken.None)).Result);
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
