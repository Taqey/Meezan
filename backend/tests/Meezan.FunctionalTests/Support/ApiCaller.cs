using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Meezan.FunctionalTests.Support;

/// <summary>Sends requests as one user, or as nobody.</summary>
public sealed class ApiCaller(HttpClient http)
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public string Language { get; set; } = "ar";

    public Task<ApiReply> GetAsync(string path) => SendAsync(HttpMethod.Get, path);
    public Task<ApiReply> PostAsync(string path, object? body = null) => SendAsync(HttpMethod.Post, path, body);
    public Task<ApiReply> PutAsync(string path, object body) => SendAsync(HttpMethod.Put, path, body);
    public Task<ApiReply> SendPatchAsync(string path, object body) => SendAsync(HttpMethod.Patch, path, body);
    public Task<ApiReply> DeleteAsync(string path, object? body = null) => SendAsync(HttpMethod.Delete, path, body);

    public void Use(JsonElement session) => (AccessToken, RefreshToken) = (session.Text("accessToken"), session.Text("refreshToken"));

    private async Task<ApiReply> SendAsync(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, "/api/v1" + path);
        request.Headers.AcceptLanguage.ParseAdd(Language);
        if (AccessToken is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await http.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        var isJson = response.Content.Headers.ContentType?.MediaType == "application/json";
        return new(response.StatusCode, isJson ? JsonSerializer.Deserialize<JsonElement>(text) : default, text);
    }
}
