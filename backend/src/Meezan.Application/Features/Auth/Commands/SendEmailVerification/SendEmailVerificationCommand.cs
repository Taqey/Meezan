using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.SendEmailVerification;

public sealed record SendEmailVerificationCommand : IRequest<ApiResponse<SendEmailVerificationResponseDto>>;
