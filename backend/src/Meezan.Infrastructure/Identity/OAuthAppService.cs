using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Infrastructure.Identity;

public sealed class OAuthAppService : IOAuthAppService
{
    private readonly IOAuthProviderService _oauth;

    public OAuthAppService(IOAuthProviderService oauth)
    {
        _oauth = oauth;
    }

    public List<OAuthProviderAvailabilityDto> GetProviders()
        => _oauth.GetProviders()
            .Select(p => new OAuthProviderAvailabilityDto(p.Provider, p.Configured))
            .ToList();

    public OAuthStartOutcomeDto Start(string provider, string callbackUrl, string returnUrl)
    {
        var res = _oauth.Start(provider, callbackUrl, returnUrl);
        return new OAuthStartOutcomeDto(res.Ok, res.AuthorizationUrl, res.ErrorMessage, res.StatusCode);
    }

    public async Task<OAuthCallbackOutcomeDto> HandleCallbackAsync(
        string provider,
        string code,
        string state,
        string callbackUrl,
        CancellationToken cancellationToken)
    {
        var res = await _oauth.HandleCallbackAsync(provider, code, state, callbackUrl, cancellationToken);
        return new OAuthCallbackOutcomeDto(res.Ok, res.RedirectUrl, res.ErrorMessage);
    }

    public async Task<AuthSessionResultDto?> ExchangeAsync(string code, CancellationToken cancellationToken)
    {
        var session = await _oauth.ExchangeAsync(code, cancellationToken);
        return session is null ? null : IdentityDtoMapper.ToSessionResultDto(session);
    }
}
