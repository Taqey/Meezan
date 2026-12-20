using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.HandleOAuthCallback;

public sealed class HandleOAuthCallbackCommandHandler
    : IRequestHandler<HandleOAuthCallbackCommand, OAuthCallbackOutcomeDto>
{
    private readonly IOAuthAppService _oauth;

    public HandleOAuthCallbackCommandHandler(IOAuthAppService oauth) => _oauth = oauth;

    public Task<OAuthCallbackOutcomeDto> Handle(
        HandleOAuthCallbackCommand request,
        CancellationToken cancellationToken)
        => _oauth.HandleCallbackAsync(request.Provider, request.Code, request.State, request.CallbackUrl, cancellationToken);
}
