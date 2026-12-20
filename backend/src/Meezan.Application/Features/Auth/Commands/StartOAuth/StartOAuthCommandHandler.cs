using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.StartOAuth;

public sealed class StartOAuthCommandHandler
    : IRequestHandler<StartOAuthCommand, OAuthStartOutcomeDto>
{
    private readonly IOAuthAppService _oauth;

    public StartOAuthCommandHandler(IOAuthAppService oauth) => _oauth = oauth;

    public Task<OAuthStartOutcomeDto> Handle(
        StartOAuthCommand request,
        CancellationToken cancellationToken)
        => Task.FromResult(_oauth.Start(request.Provider, request.CallbackUrl, request.ReturnUrl));
}
