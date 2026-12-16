namespace Meezan.WebApi.Contracts.AdminSettings;

public sealed record UpsertSettingRequest(string Key, string Value, string? Description);
