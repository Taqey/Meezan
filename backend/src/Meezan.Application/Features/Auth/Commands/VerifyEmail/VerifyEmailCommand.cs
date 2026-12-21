using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.VerifyEmail;

public sealed record VerifyEmailCommand(string? Code) : IRequest<ApiResponse<AuthUserProfileDto>>;
