namespace Meezan.Application.Common.Interfaces.Queries.Settings;

public sealed class SystemSettingDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public interface ISiteSettingsReadQuery
{
    Task<Dictionary<string, string>> GetPublicSettingsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<SystemSettingDto>> GetAllAsync(CancellationToken ct = default);
}
