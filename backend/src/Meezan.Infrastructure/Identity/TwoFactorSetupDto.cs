namespace Meezan.Infrastructure.Identity;

public sealed record TwoFactorSetupDto(string SharedKey, string AuthenticatorUri, bool TwoFactorEnabled);
