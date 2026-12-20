using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.StartOAuth;

public sealed record StartOAuthCommand(
    string Provider,
    string CallbackUrl,
    string ReturnUrl) : IRequest<OAuthStartOutcomeDto>;
