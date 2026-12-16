namespace Meezan.Application.Common.Interfaces.Queries.Settings;

public interface ISiteSettingsReadQuery
{
    Task<Dictionary<string, string>> GetPublicSettingsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<SystemSettingDto>> GetAllAsync(CancellationToken ct = default);
}
