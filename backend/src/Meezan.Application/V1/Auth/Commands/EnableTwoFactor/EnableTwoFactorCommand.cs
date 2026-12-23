using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.EnableTwoFactor;

public sealed record EnableTwoFactorCommand(string Code) : IRequest<ApiResponse<RecoveryCodesDto>>;
