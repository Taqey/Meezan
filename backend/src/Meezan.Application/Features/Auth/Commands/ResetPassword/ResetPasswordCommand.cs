using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.ResetPassword;

public sealed record ResetPasswordCommand(
    string? ResetToken,
    string? NewPassword) : IRequest<AuthActionResult<string>>;
