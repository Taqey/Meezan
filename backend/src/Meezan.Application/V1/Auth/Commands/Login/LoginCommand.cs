using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.Login;

public sealed record LoginCommand(LoginBody Body) : IRequest<ApiResponse<LoginResultDto>>;
