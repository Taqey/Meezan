using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Auth.Common.Dtos;

namespace Meezan.Application.Features.Auth.Commands.ResetPassword;

public sealed record ResetPasswordCommand(string Email, string ResetToken, string Password) : IRequest<ApiResponse<SessionDto>>;
