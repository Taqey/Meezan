using Meezan.Application.Common.Exceptions;
using Meezan.Infrastructure.DataSources.Catalog;
using System.Net;

namespace Meezan.Infrastructure.DataSources.Funds;

/// <summary>Asks for the public pages, and stops everything when the site says no.</summary>
public sealed class FundPageClient
{
    private readonly HttpClient _http;

    public FundPageClient(HttpClient http)
    {
        _http = http;
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(FundsProvider.UserAgent);
    }

    public Task<string?> GetListAsync(CancellationToken cancellationToken = default) => GetAsync(FundsProvider.ListUrl, cancellationToken);

    /// <summary>Null when there is no such page.</summary>
    public Task<string?> GetPageAsync(string page, CancellationToken cancellationToken = default) => GetAsync(FundsProvider.PageUrl(page), cancellationToken);

    private async Task<string?> GetAsync(string url, CancellationToken cancellationToken)
    {
        using var response = await _http.GetAsync(url, cancellationToken);
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable) throw new SourceRefusedException($"The source answered {(int)response.StatusCode}.");
        return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(cancellationToken) : null;
    }
}
