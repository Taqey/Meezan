using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Common.Interfaces.Security;

public interface IIdentityAuthService
{
    Task<AuthActionResult<AuthSessionResultDto>> RegisterAsync(
        string? email,
        string? password,
        string? fullName,
        string? phoneNumber,
        CancellationToken cancellationToken);

    Task<AuthActionResult<LoginOutcomeDto>> LoginAsync(
        string? email,
        string? password,
        CancellationToken cancellationToken);

    Task<AuthActionResult<AuthSessionResultDto>> RefreshAsync(
        string? refreshToken,
        CancellationToken cancellationToken);

    Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken);

    Task<AuthActionResult<AuthUserProfileDto>> GetCurrentUserAsync(string? userId);

    Task<ApiResponse<AuthUserProfileDto>> UpdateProfileAsync(
        string? userId,
        string? fullName,
        string? email,
        string? phoneNumber,
        CancellationToken cancellationToken);

    Task<ApiResponse> ChangePasswordAsync(
        string? userId,
        string? currentPassword,
        string? newPassword,
        CancellationToken cancellationToken);

    Task<ApiResponse<SendEmailVerificationResponseDto>> SendEmailVerificationAsync(
        string? userId,
        CancellationToken cancellationToken);

    Task<ApiResponse<AuthUserProfileDto>> VerifyEmailAsync(
        string? userId,
        string? code,
        CancellationToken cancellationToken);
}
