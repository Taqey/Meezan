using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Meezan.Infrastructure.Identity;

public sealed class TwoFactorAppService : ITwoFactorAppService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITwoFactorService _twoFactorService;
    private readonly IAuthTokenService _tokenService;

    public TwoFactorAppService(
        UserManager<ApplicationUser> userManager,
        ITwoFactorService twoFactorService,
        IAuthTokenService tokenService)
    {
        _userManager = userManager;
        _twoFactorService = twoFactorService;
        _tokenService = tokenService;
    }

    public async Task<AuthActionResult<TwoFactorStatusDto>> GetStatusAsync(string? userId)
    {
        var user = await FindUserAsync(userId);
        if (user is null)
            return new(false, 401, null, null);

        return new(true, 200, new TwoFactorStatusDto(user.TwoFactorEnabled, !string.IsNullOrWhiteSpace(user.PhoneNumber)), null);
    }

    public async Task<AuthActionResult<TwoFactorSetupResultDto>> SetupAsync(string? userId)
    {
        var user = await FindUserAsync(userId);
        if (user is null)
            return new(false, 401, null, null);

        var setup = await _twoFactorService.GetOrCreateSetupAsync(user);
        return new(true, 200, new TwoFactorSetupResultDto(setup.SharedKey, setup.AuthenticatorUri, setup.TwoFactorEnabled), null);
    }

    public async Task<AuthActionResult<TwoFactorToggleResponseDto>> EnableAsync(string? userId, string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return new(false, 400, null, "يرجى إدخال رمز التحقق المكون من 6 أرقام.");

        var user = await FindUserAsync(userId);
        if (user is null)
            return new(false, 401, null, null);

        var (ok, err) = await _twoFactorService.EnableAsync(user, code);
        if (!ok)
            return new(false, 400, null, err);

        return new(true, 200, new TwoFactorToggleResponseDto(true, "تم تفعيل المصادقة الثنائية (2FA) لحسابك."), null);
    }

    public async Task<AuthActionResult<TwoFactorToggleResponseDto>> DisableAsync(
        string? userId,
        string? password,
        string? code)
    {
        var user = await FindUserAsync(userId);
        if (user is null)
            return new(false, 401, null, null);

        var (ok, err) = await _twoFactorService.DisableAsync(user, password, code);
        if (!ok)
            return new(false, 400, null, err);

        return new(true, 200, new TwoFactorToggleResponseDto(false, "تم إيقاف المصادقة الثنائية لحسابك."), null);
    }

    public async Task<AuthActionResult<AuthSessionResultDto>> VerifyLoginAsync(
        string? challengeToken,
        string? code,
        string? method,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(challengeToken) || string.IsNullOrWhiteSpace(code))
            return new(false, 400, null, "جلسة التحقق ورمز 2FA مطلوبان.");

        var (valid, user, err) = await _twoFactorService.VerifyLoginChallengeAsync(challengeToken, code, method);
        if (!valid || user is null)
            return new(false, 401, null, err ?? "رمز التحقق غير صحيح.");

        var session = await _tokenService.IssueSessionAsync(user, cancellationToken);
        return new(true, 200, IdentityDtoMapper.ToSessionResultDto(session), null);
    }

    public async Task<AuthActionResult<SendLoginOtpResponseDto>> SendLoginOtpAsync(
        string? challengeToken,
        string? channel,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(challengeToken))
            return new(false, 400, null, "ChallengeToken مطلوب.");

        var (sent, delivery, err) = await _twoFactorService.SendLoginOtpAsync(challengeToken, channel ?? "email", cancellationToken);
        if (!sent)
            return new(false, 400, null, err ?? "تعذر إرسال رمز التحقق.");

        return new(true, 200, new SendLoginOtpResponseDto(true, delivery?.Delivered ?? false, delivery?.DevPreviewCode), null);
    }

    private async Task<ApplicationUser?> FindUserAsync(string? userId)
        => string.IsNullOrWhiteSpace(userId) ? null : await _userManager.FindByIdAsync(userId);
}
