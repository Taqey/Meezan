using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Common.Interfaces.Security;

public interface IPasswordResetAppService
{
    Task<AuthActionResult<ForgotPasswordResponseDto>> ForgotAsync(
        string? identifier,
        string? channel,
        CancellationToken cancellationToken);

    AuthActionResult<VerifyOtpResponseDto> VerifyOtp(
        string? identifier,
        string? channel,
        string? code);

    Task<AuthActionResult<string>> ResetAsync(
        string? resetToken,
        string? newPassword,
        CancellationToken cancellationToken);
}
