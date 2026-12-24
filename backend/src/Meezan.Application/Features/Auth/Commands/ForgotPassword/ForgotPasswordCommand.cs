using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(string Email) : IRequest<ApiResponse>;
