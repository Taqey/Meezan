using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Common.Interfaces.Security;

public interface ITwoFactorAppService
{
    Task<AuthActionResult<TwoFactorStatusDto>> GetStatusAsync(string? userId);

    Task<AuthActionResult<TwoFactorSetupResultDto>> SetupAsync(string? userId);

    Task<AuthActionResult<TwoFactorToggleResponseDto>> EnableAsync(string? userId, string? code);

    Task<AuthActionResult<TwoFactorToggleResponseDto>> DisableAsync(string? userId, string? password, string? code);

    Task<AuthActionResult<AuthSessionResultDto>> VerifyLoginAsync(
        string? challengeToken,
        string? code,
        string? method,
        CancellationToken cancellationToken);

    Task<AuthActionResult<SendLoginOtpResponseDto>> SendLoginOtpAsync(
        string? challengeToken,
        string? channel,
        CancellationToken cancellationToken);
}
