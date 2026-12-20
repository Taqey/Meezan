namespace Meezan.Infrastructure.Identity;

public sealed record OAuthCallbackResult(bool Ok, string? RedirectUrl, string? ErrorMessage);
