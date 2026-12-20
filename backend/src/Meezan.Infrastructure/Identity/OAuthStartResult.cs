namespace Meezan.Infrastructure.Identity;

public sealed record OAuthStartResult(bool Ok, string? AuthorizationUrl, string? ErrorMessage, int StatusCode);
