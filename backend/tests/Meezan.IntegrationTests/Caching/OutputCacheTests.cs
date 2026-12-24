using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Infrastructure.Caching.OutputCaching;
using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Meezan.IntegrationTests.Support;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Meezan.IntegrationTests.Caching;

public sealed class OutputCacheTests : IAsyncLifetime
{
    private WebApplication _app = null!;
    private int _renders;

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(StorageHost.Settings());
        builder.Services.AddRouting();
        builder.Services.AddMeezanStorage(builder.Configuration);
        builder.Services.AddMeezanOutputCache();
        foreach (var worker in builder.Services.Where(x => x.ServiceType == typeof(Microsoft.Extensions.Hosting.IHostedService) && x.ImplementationType?.Namespace?.StartsWith("Meezan") == true).ToList()) builder.Services.Remove(worker);
        _app = builder.Build();
        _app.UseRouting();
        _app.UseOutputCache();
        _app.MapGet("/stocks", () => $"{++_renders}").CacheOutput(OutputCachePolicies.Stocks);
        _app.MapGet("/stocks/{ticker}", (string ticker) => $"{ticker}{++_renders}").CacheOutput(OutputCachePolicies.Stock);
        _app.MapGet("/missing/{ticker}", () => Results.NotFound(++_renders)).CacheOutput(OutputCachePolicies.Stock);
        await _app.StartAsync();
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Varies_by_query_and_by_language_only()
    {
        Assert.Equal("1", await GetAsync("/stocks?page=1", "ar-EG,ar;q=0.9"));
        Assert.Equal("1", await GetAsync("/stocks?page=1", "ar"));
        Assert.Equal("1", await GetAsync("/stocks?page=1", null));
        Assert.Equal("2", await GetAsync("/stocks?page=2", "ar"));
        Assert.Equal("3", await GetAsync("/stocks?page=1", "en-US,en;q=0.9"));
        Assert.Equal("3", await GetAsync("/stocks?page=1", "en"));
    }

    [Fact]
    public async Task Evicting_the_data_tag_clears_only_the_responses_made_from_it()
    {
        await GetAsync("/stocks", "ar");
        await GetAsync("/stocks/ABUK", "ar");
        await GetAsync("/stocks/COMI", "ar");

        await _app.Services.GetRequiredService<IAppCache>().RemoveByTagAsync(CacheTags.Stock("ABUK"));

        Assert.Equal("1", await GetAsync("/stocks", "ar"));
        Assert.Equal("COMI3", await GetAsync("/stocks/COMI", "ar"));
        Assert.Equal("ABUK4", await GetAsync("/stocks/ABUK", "ar"));
    }

    [Fact]
    public async Task A_signed_in_request_never_touches_the_cache()
    {
        await GetAsync("/stocks", "ar");
        Assert.Equal("2", await GetAsync("/stocks", "ar", signedIn: true));
        Assert.Equal("3", await GetAsync("/stocks", "ar", signedIn: true));
        Assert.Equal("1", await GetAsync("/stocks", "ar"));
    }

    [Fact]
    public async Task Errors_are_not_cached()
    {
        Assert.Equal("1", await GetAsync("/missing/X", "ar"));
        Assert.Equal("2", await GetAsync("/missing/X", "ar"));
    }

    private async Task<string> GetAsync(string path, string? language, bool signedIn = false)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (language is not null) request.Headers.Add("Accept-Language", language);
        if (signedIn) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "x");
        using var response = await _app.GetTestClient().SendAsync(request);
        return await response.Content.ReadAsStringAsync();
    }
}
