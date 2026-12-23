using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Auth.Commands.DisableTwoFactor;

public sealed record DisableTwoFactorCommand(string Password, string Code) : IRequest<ApiResponse>;
