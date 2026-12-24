using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Auth.Common.Dtos;

namespace Meezan.Application.Features.Auth.Commands.VerifyEmail;

public sealed record VerifyEmailCommand(VerifyCodeBody Body) : IRequest<ApiResponse<SessionDto>>;
