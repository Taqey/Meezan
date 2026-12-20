using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(
    string? Identifier,
    string? Channel) : IRequest<AuthActionResult<ForgotPasswordResponseDto>>;
