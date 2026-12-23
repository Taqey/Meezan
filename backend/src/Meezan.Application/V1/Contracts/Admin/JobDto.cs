namespace Meezan.Application.V1.Contracts.Admin;

/// <param name="Schedule">Cron, on Cairo time.</param>
public sealed record JobDto(string Name, bool IsEnabled, string Schedule, bool IsRunning, DateTime? LastRunAt, bool? LastRunSucceeded);
