namespace Meezan.Domain.Entities.Platform;

public sealed class JobSetting
{
    public required string Name { get; init; }
    public bool IsEnabled { get; set; }

    /// <summary>Cron expression on Cairo time.</summary>
    public required string Schedule { get; set; }
    public DateTime? LastRunAt { get; set; }
    public bool? LastRunSucceeded { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
