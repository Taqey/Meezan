namespace Meezan.Infrastructure.Identity;

internal sealed record ExternalUserProfile(string ProviderKey, string Email, string FullName);
