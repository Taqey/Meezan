using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(
    string? Email,
    string? Password,
    string? FullName,
    string? PhoneNumber) : IRequest<AuthActionResult<AuthSessionResultDto>>;
