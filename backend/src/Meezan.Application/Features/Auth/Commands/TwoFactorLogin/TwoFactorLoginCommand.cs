using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Auth.Common.Dtos;

namespace Meezan.Application.Features.Auth.Commands.TwoFactorLogin;

public sealed record TwoFactorLoginCommand(TwoFactorLoginBody Body) : IRequest<ApiResponse<SessionDto>>;
