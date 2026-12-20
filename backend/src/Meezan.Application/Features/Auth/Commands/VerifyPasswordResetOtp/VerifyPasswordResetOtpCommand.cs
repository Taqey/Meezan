using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.VerifyPasswordResetOtp;

public sealed record VerifyPasswordResetOtpCommand(
    string? Identifier,
    string? Channel,
    string? Code) : IRequest<AuthActionResult<VerifyOtpResponseDto>>;
