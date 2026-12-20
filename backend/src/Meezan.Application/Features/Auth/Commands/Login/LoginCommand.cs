using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(
    string? Email,
    string? Password) : IRequest<AuthActionResult<LoginOutcomeDto>>;
