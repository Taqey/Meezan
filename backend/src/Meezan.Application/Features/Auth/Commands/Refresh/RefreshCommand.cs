using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Auth.Common.Dtos;

namespace Meezan.Application.Features.Auth.Commands.Refresh;

public sealed record RefreshCommand(string RefreshToken) : IRequest<ApiResponse<SessionDto>>;
