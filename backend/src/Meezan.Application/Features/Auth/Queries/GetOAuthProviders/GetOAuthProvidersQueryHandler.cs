using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Queries.GetOAuthProviders;

public sealed class GetOAuthProvidersQueryHandler
    : IRequestHandler<GetOAuthProvidersQuery, List<OAuthProviderAvailabilityDto>>
{
    private readonly IOAuthAppService _oauth;

    public GetOAuthProvidersQueryHandler(IOAuthAppService oauth) => _oauth = oauth;

    public Task<List<OAuthProviderAvailabilityDto>> Handle(
        GetOAuthProvidersQuery request,
        CancellationToken cancellationToken)
        => Task.FromResult(_oauth.GetProviders());
}
