using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Commands.FillIndexHistory;
using Meezan.Application.Features.DataSources.Commands.FillStockHistory;
using Meezan.Infrastructure.BackgroundJobs;
using Meezan.Infrastructure.DataSources;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Meezan.Seed.Market;

/// <summary>
/// The stock-history and index-history jobs for this machine, where jobs are off. It fetches the missing closes, leaves them in the outbox for the
/// running local API to store (so its cache is cleared too), then saves the whole history for the next seed.
/// </summary>
/// <param name="change">Lets a caller replace a service, for example the source by recorded answers.</param>
public sealed class StockHistoryFiller(SeedOptions options, Action<IServiceCollection>? change = null)
{
    private static readonly TimeSpan LongestWait = TimeSpan.FromMinutes(5);

    public async Task RunAsync(bool indices, CancellationToken cancellationToken = default)
    {
        options.EnsureOwnDatabases();
        await using var provider = Services();
        await using var scope = provider.CreateAsyncScope();
        var started = DateTime.UtcNow;
        var reply = indices
            ? await ActivatorUtilities.CreateInstance<FillIndexHistoryCommandHandler>(scope.ServiceProvider).Handle(new FillIndexHistoryCommand(), cancellationToken)
            : await ActivatorUtilities.CreateInstance<FillStockHistoryCommandHandler>(scope.ServiceProvider).Handle(new FillStockHistoryCommand(), cancellationToken);
        Console.WriteLine(reply.IsSuccess ? $"{(indices ? "Indices" : "Shares")} with new days: {reply.Data!.Updated}, left out: {reply.Data.Skipped}. Every note is in sync_runs." : $"Stopped: {reply.Message}");

        if (!await IsStoredAsync(scope.ServiceProvider.GetRequiredService<MeezanDbContext>(), started, cancellationToken))
        {
            Console.WriteLine("The new days wait in the outbox. Start the local API, then run --save-stock-history.");
            return;
        }

        await SaveAsync(scope.ServiceProvider.GetRequiredService<MeezanMongoContext>(), cancellationToken);
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        options.EnsureOwnDatabases();
        await using var provider = Services();
        await SaveAsync(provider.GetRequiredService<MeezanMongoContext>(), cancellationToken);
    }

    private async Task SaveAsync(MeezanMongoContext mongo, CancellationToken cancellationToken)
    {
        var (stocks, days) = await SavedHistory.WriteAsync(mongo, PriceSeriesKind.Stock, options.Repository, cancellationToken);
        var (indices, values) = await SavedHistory.WriteAsync(mongo, PriceSeriesKind.Index, options.Repository, cancellationToken);
        var events = await SavedStockEvents.WriteAsync(mongo, options.Repository, cancellationToken);
        Console.WriteLine($"Saved {days} closes of {stocks} shares, {values} of {indices} indices, and {events} dividends and splits for the next seed.");
    }

    private static async Task<bool> IsStoredAsync(MeezanDbContext sql, DateTime started, CancellationToken cancellationToken)
    {
        for (var until = DateTime.UtcNow + LongestWait; DateTime.UtcNow < until; await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken))
        {
            if (!await sql.OutboxMessages.AnyAsync(x => x.ProcessedAt == null && x.OccurredAt >= started, cancellationToken)) return true;
        }

        return false;
    }

    private ServiceProvider Services()
    {
        var storage = options.Storage;
        var settings = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            [$"{StorageOptions.SectionName}:{nameof(StorageOptions.Sql)}"] = storage.Sql,
            [$"{StorageOptions.SectionName}:{nameof(StorageOptions.Mongo)}"] = storage.Mongo,
            [$"{StorageOptions.SectionName}:{nameof(StorageOptions.MongoDatabase)}"] = storage.MongoDatabase
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging(logging => logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.None).AddFilter("System.Net.Http", LogLevel.Warning));
        services.AddMeezanStorage(settings);
        services.AddDataSources(Path.GetTempPath(), jobsOn: false);
        services.Replace(ServiceDescriptor.Singleton(new JobOptions(IsOn: true)));
        services.AddSingleton<ICurrentUser, SeedUser>();
        change?.Invoke(services);
        return services.BuildServiceProvider();
    }
}
