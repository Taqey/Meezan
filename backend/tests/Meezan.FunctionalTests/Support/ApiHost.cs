using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Meezan.FunctionalTests.Support;

/// <summary>The real API over HTTP, on its own databases, with a clock the tests move.</summary>
public sealed class ApiHost : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _folder = Directory.CreateTempSubdirectory("meezan-api-test").FullName;

    private MachineLock? _lock;

    public ManualTime Time { get; } = new();
    public LogKeeper Logs { get; } = new();
    public string MailFolder => Path.Combine(_folder, "mail");

    public async Task InitializeAsync()
    {
        _lock = await MachineLock.TakeAsync(TestDatabases.SqlName);
        await TestDatabases.CreateAsync();
        _ = Server;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await TestDatabases.DropAsync();
        Directory.Delete(_folder, recursive: true);
        _lock?.Dispose();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Local");
        builder.UseSetting("MeezanStorage:Sql", TestDatabases.Sql);
        builder.UseSetting("MeezanStorage:Mongo", TestDatabases.Mongo);
        builder.UseSetting("MeezanStorage:MongoDatabase", TestDatabases.MongoName);
        builder.UseSetting("Local:Folder", _folder);
        builder.UseSetting("RateLimits:PerMinute", "100000");
        builder.UseSetting("RateLimits:AuthPerMinute", "100000");
        builder.UseSetting("Google:ClientIds:0", GoogleTokens.ClientId);
        builder.ConfigureLogging(logging => logging.AddProvider(Logs));
        builder.ConfigureTestServices(services => services.Replace(ServiceDescriptor.Singleton<TimeProvider>(Time)).Replace(ServiceDescriptor.Singleton(GoogleTokens.Keys)));
    }
}
