using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.DisableTwoFactor;

public sealed record DisableTwoFactorCommand(string Password, string Code) : IRequest<ApiResponse>;
