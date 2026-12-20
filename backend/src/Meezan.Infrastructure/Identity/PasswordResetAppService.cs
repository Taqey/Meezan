using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Meezan.Infrastructure.Identity;

public sealed class PasswordResetAppService : IPasswordResetAppService
{
    private const string OtpPurpose = "password-reset";
    private const string ResetTokenPurpose = "password-reset-verified";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IOtpService _otpService;
    private readonly IOtpDeliveryService _delivery;
    private readonly IAuthTokenService _tokenService;

    public PasswordResetAppService(
        UserManager<ApplicationUser> userManager,
        IOtpService otpService,
        IOtpDeliveryService delivery,
        IAuthTokenService tokenService)
    {
        _userManager = userManager;
        _otpService = otpService;
        _delivery = delivery;
        _tokenService = tokenService;
    }

    public async Task<AuthActionResult<ForgotPasswordResponseDto>> ForgotAsync(
        string? identifier,
        string? channel,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(identifier))
            return new(false, 400, null, "يرجى إدخال البريد الإلكتروني أو رقم الهاتف.");

        var normalizedChannel = NormalizeChannel(channel);
        var trimmedIdentifier = identifier.Trim();
        var user = await FindUserByChannelAsync(normalizedChannel, trimmedIdentifier);

        string? devPreviewCode = null;
        var delivered = false;

        if (user is not null)
        {
            var code = _otpService.GenerateAndStore(OtpPurpose, normalizedChannel, trimmedIdentifier, user.Id);
            var dest = normalizedChannel == "phone" ? (user.PhoneNumber ?? trimmedIdentifier) : (user.Email ?? trimmedIdentifier);
            var delivery = await _delivery.SendOtpAsync(normalizedChannel, dest, code, "استعادة كلمة المرور", cancellationToken);
            delivered = delivery.Delivered;
            devPreviewCode = delivery.DevPreviewCode;
        }

        var message = normalizedChannel == "phone"
            ? "إذا كان رقم الهاتف مسجلاً لدينا، فقد تم إرسال رمز التحقق إليه."
            : "إذا كان البريد الإلكتروني مسجلاً لدينا، فقد تم إرسال رمز التحقق إليه.";

        return new(true, 200, new ForgotPasswordResponseDto(message, normalizedChannel, delivered, devPreviewCode), null);
    }

    public AuthActionResult<VerifyOtpResponseDto> VerifyOtp(
        string? identifier,
        string? channel,
        string? code)
    {
        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(code))
            return new(false, 400, null, "البيانات ورمز التحقق مطلوبان.");

        var normalizedChannel = NormalizeChannel(channel);
        var (ok, userId, error) = _otpService.Verify(OtpPurpose, normalizedChannel, identifier.Trim(), code);
        if (!ok || string.IsNullOrWhiteSpace(userId))
            return new(false, 400, null, error ?? "رمز التحقق غير صالح.");

        var resetToken = _otpService.IssueOneTimeToken(ResetTokenPurpose, userId, TimeSpan.FromMinutes(10));
        return new(true, 200, new VerifyOtpResponseDto(resetToken), null);
    }

    public async Task<AuthActionResult<string>> ResetAsync(
        string? resetToken,
        string? newPassword,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(resetToken) || string.IsNullOrWhiteSpace(newPassword))
            return new(false, 400, null, "رمز الاستعادة وكلمة المرور الجديدة مطلوبان.");

        var userId = _otpService.ConsumeOneTimeToken(ResetTokenPurpose, resetToken);
        if (string.IsNullOrWhiteSpace(userId))
            return new(false, 400, null, "انتهت صلاحية جلسة استعادة كلمة المرور. يرجى إعادة المحاولة.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return new(false, 400, null, "الحساب غير موجود.");

        var identityResetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, identityResetToken, newPassword);
        if (!result.Succeeded)
            return new(false, 400, null, string.Join(" ", result.Errors.Select(e => e.Description)));

        await _tokenService.RevokeAllUserTokensAsync(user.Id, cancellationToken);
        return new(true, 200, "تم تغيير كلمة المرور بنجاح. يمكنك تسجيل الدخول الآن.", null);
    }

    private async Task<ApplicationUser?> FindUserByChannelAsync(string channel, string identifier)
    {
        if (channel == "phone")
        {
            var normalized = NormalizePhone(identifier);
            return _userManager.Users
                .FirstOrDefault(u => u.PhoneNumber != null &&
                    (u.PhoneNumber == identifier || u.PhoneNumber == normalized));
        }

        return await _userManager.FindByEmailAsync(identifier.ToLowerInvariant());
    }

    private static string NormalizeChannel(string? channel)
        => string.Equals(channel, "phone", StringComparison.OrdinalIgnoreCase) ? "phone" : "email";

    private static string NormalizePhone(string phone)
        => phone.Replace(" ", string.Empty).Replace("-", string.Empty).Trim();
}
