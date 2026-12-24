using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Persistence.Mongo;

/// <summary>Creates the indexes at startup. When MongoDB is down it tries again, and the API starts anyway.</summary>
internal sealed class MongoIndexWorker(MeezanMongoContext mongo, ILogger<MongoIndexWorker> logger) : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await mongo.EnsureIndexesAsync(stoppingToken);
                return;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning("MongoDB indexes are not created yet ({Error}). Trying again in {Seconds} seconds.", exception.GetType().Name, RetryDelay.TotalSeconds);
                await Task.Delay(RetryDelay, stoppingToken);
            }
        }
    }
}
