namespace Meezan.Infrastructure.Identity;

public interface IOAuthProviderService
{
    IReadOnlyList<OAuthProviderAvailability> GetProviders();
    OAuthStartResult Start(string provider, string callbackUrl, string returnUrl);
    Task<OAuthCallbackResult> HandleCallbackAsync(string provider, string code, string state, string callbackUrl, CancellationToken ct);
    Task<AuthSessionDto?> ExchangeAsync(string exchangeCode, CancellationToken ct);
}
