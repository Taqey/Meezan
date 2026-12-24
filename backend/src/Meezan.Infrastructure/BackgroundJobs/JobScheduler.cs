using Meezan.Application.Common.Interfaces.Jobs;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Infrastructure.DataSources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.BackgroundJobs;

/// <summary>Looks every half minute for enabled jobs whose Cairo time has come. Not registered in Local.</summary>
internal sealed class JobScheduler(IServiceScopeFactory scopes, IJobRunner runner, TimeProvider time, ILogger<JobScheduler> logger) : BackgroundService
{
    private static readonly TimeSpan Every = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await StartDueAsync(stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning("The job settings could not be read ({Error}).", exception.GetType().Name);
            }

            await Task.Delay(Every, stoppingToken);
        }
    }

    private async Task StartDueAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        foreach (var setting in await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().System.GetJobsAsync(cancellationToken))
        {
            if (JobCatalog.Find(setting.Name) is { } job && JobTiming.IsDue(setting, time.GetUtcNow().UtcDateTime, job.CatchUp)) runner.TryStart(job);
        }
    }
}
