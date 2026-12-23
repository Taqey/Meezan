using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.TwoFactorLogin;

public sealed record TwoFactorLoginCommand(TwoFactorLoginBody Body) : IRequest<ApiResponse<SessionDto>>;
