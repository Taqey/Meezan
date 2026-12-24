using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.ResendCode;

public sealed record ResendCodeCommand(string Email) : IRequest<ApiResponse>;
