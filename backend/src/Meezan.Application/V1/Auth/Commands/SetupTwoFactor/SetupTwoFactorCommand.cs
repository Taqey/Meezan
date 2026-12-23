using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.SetupTwoFactor;

public sealed record SetupTwoFactorCommand : IRequest<ApiResponse<TwoFactorSetupDto>>;
