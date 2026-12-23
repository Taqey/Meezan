using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Auth.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(string Email) : IRequest<ApiResponse>;
