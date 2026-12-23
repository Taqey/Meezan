using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.ResetPassword;

public sealed record ResetPasswordCommand(string Email, string ResetToken, string Password) : IRequest<ApiResponse<SessionDto>>;
