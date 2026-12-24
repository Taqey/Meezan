namespace Meezan.Application.Features.DataSources.Queries.GetJobs;

/// <param name="Schedule">Cron, on Cairo time.</param>
public sealed record JobDto(string Name, bool IsEnabled, string Schedule, bool IsRunning, DateTime? LastRunAt, bool? LastRunSucceeded);
