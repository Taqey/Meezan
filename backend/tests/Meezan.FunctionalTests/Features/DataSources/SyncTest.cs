using MediatR;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.FunctionalTests.Support;
using Meezan.Infrastructure.BackgroundJobs;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Indices.Values;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http;

namespace Meezan.FunctionalTests.Features.DataSources;

/// <summary>A host of its own where the sources are on, but every request ends in <see cref="Sources"/>.</summary>
public abstract class SyncTest : AdminTest, IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _connected;

    protected SyncTest(ApiHost host) : base(host) => _connected = host.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
    {
        services.Replace(ServiceDescriptor.Singleton(new JobOptions(IsOn: true)));
        services.Replace(ServiceDescriptor.Singleton(new SourcePace(TimeSpan.Zero)));
        services.Replace(ServiceDescriptor.Singleton<IIndexValueSocket>(Sources));
        services.Replace(ServiceDescriptor.Singleton<IStockHistorySource>(Sources));
        services.Replace(ServiceDescriptor.Singleton<IIndexHistorySource>(Sources));
        services.ConfigureAll<HttpClientFactoryOptions>(options => options.HttpMessageHandlerBuilderActions.Add(handlers => handlers.PrimaryHandler = Sources));
    }));

    protected RecordedSources Sources { get; } = new();
    protected IServiceProvider Services => _connected.Services;

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _connected.DisposeAsync();

    protected ApiCaller Connected(ApiCaller caller) => new(_connected.CreateClient()) { AccessToken = caller.AccessToken, Language = caller.Language };

    protected async Task<ApiResponse<SyncResultDto>> SendAsync(IRequest<ApiResponse<SyncResultDto>> command)
    {
        await using var scope = Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);
    }

    /// <summary>One row of the market scan: name, close, change, market cap, currency, P/E, P/B, open, high, low, then amount, first day without it and day of payment of the last dividend and of the coming one.</summary>
    protected static string Scan(params object?[][] rows) =>
        System.Text.Json.JsonSerializer.Serialize(new { totalCount = rows.Length, data = rows.Select(row => new { s = "EGX:" + row[0], d = row }) });
}
