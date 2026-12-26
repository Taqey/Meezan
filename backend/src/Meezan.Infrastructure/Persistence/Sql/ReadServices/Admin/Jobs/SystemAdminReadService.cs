using Meezan.Application.Common.Interfaces.Jobs;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Queries.GetJobs;
using Meezan.Application.Features.DataSources.Queries.GetStorageHealth;
using Meezan.Infrastructure.Caching;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Jobs;

internal sealed class SystemAdminReadService(ISqlConnectionFactory connections, MeezanMongoContext mongo, IJobRunner runner, IServiceProvider services, TimeProvider time) : ISystemAdminReadService
{
    private const string JobsSql = "SELECT j.Name, j.IsEnabled, j.Schedule, CAST(0 AS bit) AS IsRunning, j.LastRunAt, j.LastRunSucceeded FROM app.JobSettings j;";
    private const string WaitingSql = "SELECT COUNT(*) FROM app.OutboxMessages m WHERE m.ProcessedAt IS NULL AND m.OccurredAt < @Before;";
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(3);

    public async Task<IReadOnlyList<JobDto>> GetJobsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        var saved = (await ReadSql.ListAsync<JobDto>(connection, JobsSql, null, cancellationToken)).ToDictionary(x => x.Name);
        return [.. JobCatalog.All.Select(job =>
        {
            var setting = saved.GetValueOrDefault(job.Name) ?? new JobDto(job.Name, job.DefaultEnabled, job.DefaultSchedule, false, null, null);
            return setting with { IsRunning = runner.IsRunning(job.Name), LastRunAt = WireText.Utc(setting.LastRunAt) };
        })];
    }

    public async Task<StorageHealthDto> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        int? waiting = null;
        var sql = await AnswersAsync(async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            waiting = await ReadSql.FirstAsync<int>(connection, WaitingSql, new { Before = time.GetUtcNow().UtcDateTime.AddMinutes(-1) }, token);
        }, cancellationToken);
        var document = await AnswersAsync(token => mongo.Database.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: token), cancellationToken);
        var redis = services.GetService<RedisConnection>() is { } connected ? await AnswersAsync(async _ => await (await connected.GetAsync()).GetDatabase().PingAsync(), cancellationToken) : (bool?)null;
        return new(sql, document, redis, waiting);
    }

    private static async Task<bool> AnswersAsync(Func<CancellationToken, Task> ask, CancellationToken cancellationToken)
    {
        using var patience = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        patience.CancelAfter(Patience);
        try
        {
            await ask(patience.Token).WaitAsync(patience.Token);
            return true;
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }
}
