using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Auth.Common.Dtos;

namespace Meezan.Application.Features.Auth.Commands.GoogleLogin;

public sealed record GoogleLoginCommand(GoogleLoginBody Body) : IRequest<ApiResponse<LoginResultDto>>;
