namespace Meezan.Domain.Entities.Platform;

public sealed class SystemSetting
{
    public required string Key { get; init; }
    public required string Value { get; set; }
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
