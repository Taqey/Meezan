using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Meezan.IntegrationTests.Support;

/// <summary>The storage registration exactly as the API uses it. Not started, so no worker runs until the test asks.</summary>
internal static class StorageHost
{
    public static IHost Build(string? redis = null)
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Configuration.AddInMemoryCollection(Settings(redis));
        builder.Logging.SetMinimumLevel(LogLevel.None);
        builder.Services.AddMeezanStorage(builder.Configuration);
        return builder.Build();
    }

    public static Dictionary<string, string?> Settings(string? redis = null) => new()
    {
        ["MeezanStorage:Sql"] = TestDatabases.Sql,
        ["MeezanStorage:Mongo"] = TestDatabases.Mongo,
        ["MeezanStorage:MongoDatabase"] = TestDatabases.MongoName,
        ["MeezanStorage:Redis"] = redis
    };
}
