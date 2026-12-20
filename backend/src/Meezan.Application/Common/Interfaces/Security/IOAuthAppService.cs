using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Common.Interfaces.Security;

public interface IOAuthAppService
{
    List<OAuthProviderAvailabilityDto> GetProviders();

    OAuthStartOutcomeDto Start(string provider, string callbackUrl, string returnUrl);

    Task<OAuthCallbackOutcomeDto> HandleCallbackAsync(
        string provider,
        string code,
        string state,
        string callbackUrl,
        CancellationToken cancellationToken);

    Task<AuthSessionResultDto?> ExchangeAsync(string code, CancellationToken cancellationToken);
}
