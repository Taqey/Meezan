using Meezan.Application.Common.Interfaces.Caching;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Identity;

public sealed class OAuthProviderService : IOAuthProviderService
{
    private static readonly string[] SupportedProviders = ["google", "facebook", "twitter"];

    private readonly IConfiguration _config;
    private readonly IMarketCacheService _cache;
    private readonly OAuthProviderProfileClient _profileClient;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthTokenService _tokenService;
    private readonly ILogger<OAuthProviderService> _logger;

    public OAuthProviderService(
        IConfiguration config,
        IMarketCacheService cache,
        IHttpClientFactory httpClientFactory,
        UserManager<ApplicationUser> userManager,
        IAuthTokenService tokenService,
        ILogger<OAuthProviderService> logger)
    {
        _config = config;
        _cache = cache;
        _profileClient = new OAuthProviderProfileClient(httpClientFactory);
        _userManager = userManager;
        _tokenService = tokenService;
        _logger = logger;
    }

    public IReadOnlyList<OAuthProviderAvailability> GetProviders()
        => SupportedProviders.Select(p => new OAuthProviderAvailability(p, IsConfigured(p))).ToList();

    public OAuthStartResult Start(string provider, string callbackUrl, string returnUrl)
    {
        var norm = provider.Trim().ToLowerInvariant();
        if (!SupportedProviders.Contains(norm))
            return new OAuthStartResult(false, null, "مزود تسجيل الدخول غير مدعوم.", 400);

        var (clientId, _) = GetCredentials(norm);
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return new OAuthStartResult(
                false,
                null,
                $"تسجيل الدخول عبر {OAuthPkceHelper.GetDisplayName(norm)} غير مفعّل بعد على الخادم (ينقص إعداد OAuth:{OAuthPkceHelper.ToConfigPrefix(norm)}:ClientId).",
                503);
        }

        var state = OAuthPkceHelper.CreateRandomUrlSafe(24);
        string? codeVerifier = null;
        string? codeChallenge = null;
        if (norm == "twitter")
        {
            codeVerifier = OAuthPkceHelper.CreateRandomUrlSafe(48);
            codeChallenge = OAuthPkceHelper.CreateCodeChallenge(codeVerifier);
        }

        _cache.SetAsync($"oauth:state:{state}", new OAuthStateEntry(norm, SanitizeReturnUrl(returnUrl), codeVerifier), TimeSpan.FromMinutes(10)).GetAwaiter().GetResult();

        var authUrl = norm switch
        {
            "google" => $"https://accounts.google.com/o/oauth2/v2/auth?client_id={Uri.EscapeDataString(clientId)}&redirect_uri={Uri.EscapeDataString(callbackUrl)}&response_type=code&scope={Uri.EscapeDataString("openid email profile")}&state={Uri.EscapeDataString(state)}&prompt=select_account",
            "facebook" => $"https://www.facebook.com/v20.0/dialog/oauth?client_id={Uri.EscapeDataString(clientId)}&redirect_uri={Uri.EscapeDataString(callbackUrl)}&response_type=code&scope={Uri.EscapeDataString("email,public_profile")}&state={Uri.EscapeDataString(state)}",
            "twitter" => $"https://twitter.com/i/oauth2/authorize?response_type=code&client_id={Uri.EscapeDataString(clientId)}&redirect_uri={Uri.EscapeDataString(callbackUrl)}&scope={Uri.EscapeDataString("tweet.read users.read offline.access")}&state={Uri.EscapeDataString(state)}&code_challenge={Uri.EscapeDataString(codeChallenge!)}&code_challenge_method=S256",
            _ => string.Empty
        };

        return new OAuthStartResult(true, authUrl, null, 200);
    }

    public async Task<OAuthCallbackResult> HandleCallbackAsync(
        string provider,
        string code,
        string state,
        string callbackUrl,
        CancellationToken ct)
    {
        var norm = provider.Trim().ToLowerInvariant();
        var entry = string.IsNullOrWhiteSpace(state)
            ? null
            : await _cache.GetAsync<OAuthStateEntry>($"oauth:state:{state}", ct);
        if (entry is null || entry.Provider != norm)
            return new OAuthCallbackResult(false, null, "انتهت صلاحية جلسة التحقق (State غير صالح).");

        await _cache.RemoveAsync($"oauth:state:{state}", ct);
        var (clientId, clientSecret) = GetCredentials(norm);
        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            return new OAuthCallbackResult(false, null, "إعدادات مزود OAuth غير مكتملة على الخادم.");

        try
        {
            var profile = norm switch
            {
                "google" => await _profileClient.FetchGoogleAsync(clientId, clientSecret, code, callbackUrl, ct),
                "facebook" => await _profileClient.FetchFacebookAsync(clientId, clientSecret, code, callbackUrl, ct),
                "twitter" => await _profileClient.FetchTwitterAsync(clientId, clientSecret, code, callbackUrl, entry.CodeVerifier!, ct),
                _ => null
            };

            if (profile is null)
                return new OAuthCallbackResult(false, null, "تعذر قراءة بيانات الحساب من المزود الخارجي.");

            var user = await FindOrCreateExternalUserAsync(norm, profile);
            if (user is null)
                return new OAuthCallbackResult(false, null, "تعذر ربط أو إنشاء الحساب.");

            var exchangeCode = OAuthPkceHelper.CreateRandomUrlSafe(32);
            await _cache.SetAsync($"oauth:exchange:{exchangeCode}", user.Id, TimeSpan.FromMinutes(3), ct);

            var sep = entry.ReturnUrl.Contains('?') ? "&" : "?";
            return new OAuthCallbackResult(true, $"{entry.ReturnUrl}{sep}code={Uri.EscapeDataString(exchangeCode)}", null);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "OAuth callback failed for provider {Provider}", norm);
            return new OAuthCallbackResult(false, null, "حدث خطأ أثناء إتمام تسجيل الدخول الخارجي.");
        }
    }

    public async Task<AuthSessionDto?> ExchangeAsync(string exchangeCode, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(exchangeCode)) return null;
        var key = $"oauth:exchange:{exchangeCode}";
        var userId = await _cache.GetAsync<string>(key, ct);
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        await _cache.RemoveAsync(key, ct);
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return null;

        return await _tokenService.IssueSessionAsync(user, ct);
    }

    private async Task<ApplicationUser?> FindOrCreateExternalUserAsync(string provider, ExternalUserProfile profile)
    {
        var loginProvider = OAuthPkceHelper.ToConfigPrefix(provider);
        var user = await _userManager.FindByLoginAsync(loginProvider, profile.ProviderKey);
        if (user is not null) return user;

        var email = profile.Email.Trim().ToLowerInvariant();
        user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = string.IsNullOrWhiteSpace(profile.FullName) ? email.Split('@')[0] : profile.FullName.Trim()
            };
            var create = await _userManager.CreateAsync(user);
            if (!create.Succeeded) return null;
            await _userManager.AddToRoleAsync(user, IdentitySeeder.RoleUser);
        }

        await _userManager.AddLoginAsync(user, new UserLoginInfo(loginProvider, profile.ProviderKey, OAuthPkceHelper.GetDisplayName(provider)));
        return user;
    }

    private bool IsConfigured(string provider)
    {
        var (id, secret) = GetCredentials(provider);
        return !string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(secret);
    }

    private (string? ClientId, string? ClientSecret) GetCredentials(string provider)
    {
        var prefix = OAuthPkceHelper.ToConfigPrefix(provider);
        return (_config[$"OAuth:{prefix}:ClientId"], _config[$"OAuth:{prefix}:ClientSecret"]);
    }

    private string SanitizeReturnUrl(string returnUrl)
    {
        var allowedOrigins = _config.GetSection("OAuth:AllowedReturnOrigins").Get<string[]>()
            ?? ["http://localhost:3000", "https://localhost:3000", "https://meezan-beta-six.vercel.app"];

        if (Uri.TryCreate(returnUrl, UriKind.Absolute, out var uri))
        {
            var origin = $"{uri.Scheme}://{uri.Authority}";
            if (allowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase))
                return returnUrl;
        }
        return "https://meezan-beta-six.vercel.app/auth/callback";
    }
}
