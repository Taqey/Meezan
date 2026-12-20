namespace Meezan.Infrastructure.Identity;

internal sealed record OAuthStateEntry(string Provider, string ReturnUrl, string? CodeVerifier);
