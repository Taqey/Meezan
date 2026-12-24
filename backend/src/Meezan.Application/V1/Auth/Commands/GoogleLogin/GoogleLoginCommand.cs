using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.GoogleLogin;

public sealed record GoogleLoginCommand(GoogleLoginBody Body) : IRequest<ApiResponse<LoginResultDto>>;
