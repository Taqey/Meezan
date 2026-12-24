namespace Meezan.Migrate.Old;

public sealed record OldLogin(string UserId, string LoginProvider, string ProviderKey, string? ProviderDisplayName);
