using Meezan.Application.Common.Exceptions;
using Meezan.Infrastructure.DataSources.Catalog;
using System.Net;

namespace Meezan.Infrastructure.DataSources.Gold;

/// <summary>Asks for the one public page, and says so when the site refuses.</summary>
public sealed class GoldPageClient
{
    private readonly HttpClient _http;

    public GoldPageClient(HttpClient http)
    {
        _http = http;
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(GoldProvider.UserAgent);
    }

    public async Task<string?> GetAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync(GoldProvider.PageUrl, cancellationToken);
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable) throw new SourceRefusedException($"The source answered {(int)response.StatusCode}.");
        return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(cancellationToken) : null;
    }
}
