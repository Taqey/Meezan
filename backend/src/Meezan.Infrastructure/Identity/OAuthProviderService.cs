using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Meezan.Application.Common.Interfaces.Caching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Identity;

public sealed record OAuthProviderAvailability(string Provider, bool Configured);

public sealed record OAuthStartResult(bool Ok, string? AuthorizationUrl, string? ErrorMessage, int StatusCode);

public sealed record OAuthCallbackResult(bool Ok, string? RedirectUrl, string? ErrorMessage);

public interface IOAuthProviderService
{
    IReadOnlyList<OAuthProviderAvailability> GetProviders();
    OAuthStartResult Start(string provider, string callbackUrl, string returnUrl);
    Task<OAuthCallbackResult> HandleCallbackAsync(string provider, string code, string state, string callbackUrl, CancellationToken ct);
    Task<AuthSessionDto?> ExchangeAsync(string exchangeCode, CancellationToken ct);
}

public sealed class OAuthProviderService : IOAuthProviderService
{
    private static readonly string[] SupportedProviders = ["google", "facebook", "twitter"];

    private sealed record OAuthStateEntry(string Provider, string ReturnUrl, string? CodeVerifier);
    private sealed record ExternalUserProfile(string ProviderKey, string Email, string FullName);

    private readonly IConfiguration _config;
    private readonly IMarketCacheService _cache;
    private readonly IHttpClientFactory _httpClientFactory;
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
        _httpClientFactory = httpClientFactory;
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
                $"تسجيل الدخول عبر {GetDisplayName(norm)} غير مفعّل بعد على الخادم (ينقص إعداد OAuth:{ToConfigPrefix(norm)}:ClientId).",
                503);
        }

        var state = CreateRandomUrlSafe(24);
        string? codeVerifier = null;
        string? codeChallenge = null;
        if (norm == "twitter")
        {
            codeVerifier = CreateRandomUrlSafe(48);
            codeChallenge = Convert.ToBase64String(SHA256.HashData(Encoding.ASCII.GetBytes(codeVerifier)))
                .Replace('+', '-').Replace('/', '_').TrimEnd('=');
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
                "google" => await FetchGoogleProfileAsync(clientId, clientSecret, code, callbackUrl, ct),
                "facebook" => await FetchFacebookProfileAsync(clientId, clientSecret, code, callbackUrl, ct),
                "twitter" => await FetchTwitterProfileAsync(clientId, clientSecret, code, callbackUrl, entry.CodeVerifier!, ct),
                _ => null
            };

            if (profile is null)
                return new OAuthCallbackResult(false, null, "تعذر قراءة بيانات الحساب من المزود الخارجي.");

            var user = await FindOrCreateExternalUserAsync(norm, profile);
            if (user is null)
                return new OAuthCallbackResult(false, null, "تعذر ربط أو إنشاء الحساب.");

            var exchangeCode = CreateRandomUrlSafe(32);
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
        var loginProvider = ToConfigPrefix(provider);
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

        await _userManager.AddLoginAsync(user, new UserLoginInfo(loginProvider, profile.ProviderKey, GetDisplayName(provider)));
        return user;
    }

    private async Task<ExternalUserProfile?> FetchGoogleProfileAsync(
        string clientId, string clientSecret, string code, string callbackUrl, CancellationToken ct)
    {
        var client = _httpClientFactory.CreateClient("OAuth");
        using var tokenReq = new HttpRequestMessage(HttpMethod.Post, "https://oauth2.googleapis.com/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["code"] = code,
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["redirect_uri"] = callbackUrl,
                ["grant_type"] = "authorization_code"
            })
        };
        using var tokenResp = await client.SendAsync(tokenReq, ct);
        if (!tokenResp.IsSuccessStatusCode) return null;

        using var tokenDoc = JsonDocument.Parse(await tokenResp.Content.ReadAsStringAsync(ct));
        var accessToken = tokenDoc.RootElement.GetProperty("access_token").GetString();
        if (string.IsNullOrWhiteSpace(accessToken)) return null;

        using var userReq = new HttpRequestMessage(HttpMethod.Get, "https://www.googleapis.com/oauth2/v3/userinfo");
        userReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var userResp = await client.SendAsync(userReq, ct);
        if (!userResp.IsSuccessStatusCode) return null;

        using var userDoc = JsonDocument.Parse(await userResp.Content.ReadAsStringAsync(ct));
        var root = userDoc.RootElement;
        var sub = root.GetProperty("sub").GetString();
        var email = root.TryGetProperty("email", out var em) ? em.GetString() : null;
        var name = root.TryGetProperty("name", out var nm) ? nm.GetString() : null;
        if (string.IsNullOrWhiteSpace(sub) || string.IsNullOrWhiteSpace(email)) return null;

        return new ExternalUserProfile(sub, email, name ?? email.Split('@')[0]);
    }

    private async Task<ExternalUserProfile?> FetchFacebookProfileAsync(
        string clientId, string clientSecret, string code, string callbackUrl, CancellationToken ct)
    {
        var client = _httpClientFactory.CreateClient("OAuth");
        var tokenUrl = $"https://graph.facebook.com/v20.0/oauth/access_token?client_id={Uri.EscapeDataString(clientId)}&redirect_uri={Uri.EscapeDataString(callbackUrl)}&client_secret={Uri.EscapeDataString(clientSecret)}&code={Uri.EscapeDataString(code)}";
        using var tokenResp = await client.GetAsync(tokenUrl, ct);
        if (!tokenResp.IsSuccessStatusCode) return null;

        using var tokenDoc = JsonDocument.Parse(await tokenResp.Content.ReadAsStringAsync(ct));
        var accessToken = tokenDoc.RootElement.GetProperty("access_token").GetString();
        if (string.IsNullOrWhiteSpace(accessToken)) return null;

        var meUrl = $"https://graph.facebook.com/me?fields=id,name,email&access_token={Uri.EscapeDataString(accessToken)}";
        using var meResp = await client.GetAsync(meUrl, ct);
        if (!meResp.IsSuccessStatusCode) return null;

        using var meDoc = JsonDocument.Parse(await meResp.Content.ReadAsStringAsync(ct));
        var root = meDoc.RootElement;
        var id = root.GetProperty("id").GetString();
        var name = root.TryGetProperty("name", out var nm) ? nm.GetString() : null;
        var email = root.TryGetProperty("email", out var em) ? em.GetString() : null;
        if (string.IsNullOrWhiteSpace(id)) return null;

        var resolvedEmail = !string.IsNullOrWhiteSpace(email) ? email : $"fb_{id}@users.meezan.local";
        return new ExternalUserProfile(id, resolvedEmail, name ?? "Facebook User");
    }

    private async Task<ExternalUserProfile?> FetchTwitterProfileAsync(
        string clientId, string clientSecret, string code, string callbackUrl, string codeVerifier, CancellationToken ct)
    {
        var client = _httpClientFactory.CreateClient("OAuth");
        using var tokenReq = new HttpRequestMessage(HttpMethod.Post, "https://api.twitter.com/2/oauth2/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["code"] = code,
                ["grant_type"] = "authorization_code",
                ["redirect_uri"] = callbackUrl,
                ["code_verifier"] = codeVerifier
            })
        };
        var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
        tokenReq.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);

        using var tokenResp = await client.SendAsync(tokenReq, ct);
        if (!tokenResp.IsSuccessStatusCode) return null;

        using var tokenDoc = JsonDocument.Parse(await tokenResp.Content.ReadAsStringAsync(ct));
        var accessToken = tokenDoc.RootElement.GetProperty("access_token").GetString();
        if (string.IsNullOrWhiteSpace(accessToken)) return null;

        using var meReq = new HttpRequestMessage(HttpMethod.Get, "https://api.twitter.com/2/users/me");
        meReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var meResp = await client.SendAsync(meReq, ct);
        if (!meResp.IsSuccessStatusCode) return null;

        using var meDoc = JsonDocument.Parse(await meResp.Content.ReadAsStringAsync(ct));
        if (!meDoc.RootElement.TryGetProperty("data", out var data)) return null;
        var id = data.GetProperty("id").GetString();
        var name = data.TryGetProperty("name", out var nm) ? nm.GetString() : null;
        var username = data.TryGetProperty("username", out var un) ? un.GetString() : null;
        if (string.IsNullOrWhiteSpace(id)) return null;

        var syntheticEmail = $"x_{id}@users.meezan.local";
        return new ExternalUserProfile(id, syntheticEmail, name ?? username ?? "X User");
    }

    private bool IsConfigured(string provider)
    {
        var (id, secret) = GetCredentials(provider);
        return !string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(secret);
    }

    private (string? ClientId, string? ClientSecret) GetCredentials(string provider)
    {
        var prefix = ToConfigPrefix(provider);
        return (_config[$"OAuth:{prefix}:ClientId"], _config[$"OAuth:{prefix}:ClientSecret"]);
    }

    private static string ToConfigPrefix(string provider) => provider.ToLowerInvariant() switch
    {
        "google" => "Google",
        "facebook" => "Facebook",
        "twitter" => "Twitter",
        _ => provider
    };

    private static string GetDisplayName(string provider) => provider.ToLowerInvariant() switch
    {
        "google" => "Google",
        "facebook" => "Facebook",
        "twitter" => "Twitter (X)",
        _ => provider
    };

    private static string CreateRandomUrlSafe(int bytesCount)
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(bytesCount))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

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
