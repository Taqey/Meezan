using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.SetupTwoFactor;

public sealed record SetupTwoFactorCommand : IRequest<ApiResponse<TwoFactorSetupDto>>;
