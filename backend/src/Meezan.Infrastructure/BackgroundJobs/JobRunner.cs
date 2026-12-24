using MediatR;
using Meezan.Application.Common.Interfaces.Jobs;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.DataSources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Meezan.Infrastructure.BackgroundJobs;

/// <summary>One job at a time, so runs that were missed together never ask one source at once.</summary>
internal sealed class JobRunner(IServiceScopeFactory scopes, JobOptions options, TimeProvider time, IHostApplicationLifetime lifetime, ILogger<JobRunner> logger) : IJobRunner
{
    private readonly ConcurrentDictionary<string, byte> _running = new();
    private readonly SemaphoreSlim _turn = new(1, 1);

    public bool IsOn => options.IsOn;

    public bool IsRunning(string name) => _running.ContainsKey(name);

    public bool TryStart(JobDefinition job)
    {
        if (!IsOn || !_running.TryAdd(job.Name, 0)) return false;
        _ = Task.Run(() => RunInTurnAsync(job, lifetime.ApplicationStopping));
        return true;
    }

    private async Task RunInTurnAsync(JobDefinition job, CancellationToken cancellationToken)
    {
        try
        {
            await _turn.WaitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            _running.TryRemove(job.Name, out _);
            return;
        }

        try
        {
            await RunAsync(job, cancellationToken);
        }
        finally
        {
            _turn.Release();
        }
    }

    private async Task RunAsync(JobDefinition job, CancellationToken cancellationToken)
    {
        var (startedAt, succeeded) = (time.GetUtcNow().UtcDateTime, false);
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            succeeded = (await scope.ServiceProvider.GetRequiredService<IMediator>().Send(job.Command(), cancellationToken)).IsSuccess;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Job {Job} failed.", job.Name);
        }

        try
        {
            await SaveResultAsync(job, startedAt, succeeded);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The result of job {Job} was not saved.", job.Name);
        }
        finally
        {
            _running.TryRemove(job.Name, out _);
        }
    }

    private async Task SaveResultAsync(JobDefinition job, DateTime startedAt, bool succeeded)
    {
        await using var scope = scopes.CreateAsyncScope();
        var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var setting = await work.System.GetJobAsync(job.Name);
        if (setting is null) work.System.Add(setting = new JobSetting { Name = job.Name, Schedule = job.DefaultSchedule, UpdatedAt = startedAt });
        (setting.LastRunAt, setting.LastRunSucceeded) = (startedAt, succeeded);
        await work.SaveChangesAsync();
    }
}
