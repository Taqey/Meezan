using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Meezan.Infrastructure.Identity;

internal sealed class OAuthProviderProfileClient
{
    private readonly IHttpClientFactory _httpClientFactory;

    public OAuthProviderProfileClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ExternalUserProfile?> FetchGoogleAsync(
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

    public async Task<ExternalUserProfile?> FetchFacebookAsync(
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

    public async Task<ExternalUserProfile?> FetchTwitterAsync(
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
}
