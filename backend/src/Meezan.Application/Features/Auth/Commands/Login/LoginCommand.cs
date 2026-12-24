using MediatR;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(LoginBody Body) : IRequest<ApiResponse<LoginResultDto>>;
