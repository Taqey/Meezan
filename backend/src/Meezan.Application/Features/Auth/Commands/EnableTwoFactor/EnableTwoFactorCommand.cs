using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.EnableTwoFactor;

public sealed record EnableTwoFactorCommand(string Code) : IRequest<ApiResponse<RecoveryCodesDto>>;
