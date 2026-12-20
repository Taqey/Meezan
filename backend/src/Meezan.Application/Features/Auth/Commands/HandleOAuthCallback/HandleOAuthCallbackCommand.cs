using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.HandleOAuthCallback;

public sealed record HandleOAuthCallbackCommand(
    string Provider,
    string Code,
    string State,
    string CallbackUrl) : IRequest<OAuthCallbackOutcomeDto>;
