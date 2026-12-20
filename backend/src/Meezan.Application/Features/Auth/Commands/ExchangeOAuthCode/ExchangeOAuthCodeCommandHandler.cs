using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.ExchangeOAuthCode;

public sealed class ExchangeOAuthCodeCommandHandler
    : IRequestHandler<ExchangeOAuthCodeCommand, AuthSessionResultDto?>
{
    private readonly IOAuthAppService _oauth;

    public ExchangeOAuthCodeCommandHandler(IOAuthAppService oauth) => _oauth = oauth;

    public Task<AuthSessionResultDto?> Handle(
        ExchangeOAuthCodeCommand request,
        CancellationToken cancellationToken)
        => _oauth.ExchangeAsync(request.Code, cancellationToken);
}
