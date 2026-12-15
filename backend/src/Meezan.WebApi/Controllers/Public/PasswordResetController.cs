using Meezan.Infrastructure.Identity;
using Meezan.WebApi.Auth;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/auth/password")]
public class PasswordResetController : ControllerBase
{
    private const string OtpPurpose = "password-reset";
    private const string ResetTokenPurpose = "password-reset-verified";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IOtpService _otpService;
    private readonly IOtpDeliveryService _delivery;
    private readonly IAuthTokenService _tokenService;

    public PasswordResetController(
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

    public sealed record ForgotPasswordRequest(string Channel, string Identifier);
    public sealed record VerifyOtpRequest(string Channel, string Identifier, string Code);
    public sealed record ResetPasswordRequest(string ResetToken, string NewPassword);

    [HttpPost("forgot")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Forgot([FromBody] ForgotPasswordRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Identifier))
            return BadRequest(new { message = "يرجى إدخال البريد الإلكتروني أو رقم الهاتف." });

        var channel = NormalizeChannel(req.Channel);
        var identifier = req.Identifier.Trim();
        var user = await FindUserByChannelAsync(channel, identifier);

        string? devPreviewCode = null;
        var delivered = false;

        if (user is not null)
        {
            var code = _otpService.GenerateAndStore(OtpPurpose, channel, identifier, user.Id);
            var dest = channel == "phone" ? (user.PhoneNumber ?? identifier) : (user.Email ?? identifier);
            var delivery = await _delivery.SendOtpAsync(channel, dest, code, "استعادة كلمة المرور", ct);
            delivered = delivery.Delivered;
            devPreviewCode = delivery.DevPreviewCode;
        }

        // Non-enumerating response: always return 200 whether account exists or not.
        return Ok(new
        {
            message = channel == "phone"
                ? "إذا كان رقم الهاتف مسجلاً لدينا، فقد تم إرسال رمز التحقق إليه."
                : "إذا كان البريد الإلكتروني مسجلاً لدينا، فقد تم إرسال رمز التحقق إليه.",
            channel,
            delivered,
            devPreviewCode
        });
    }

    [HttpPost("verify-otp")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public IActionResult VerifyOtp([FromBody] VerifyOtpRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Identifier) || string.IsNullOrWhiteSpace(req.Code))
            return BadRequest(new { message = "البيانات ورمز التحقق مطلوبان." });

        var channel = NormalizeChannel(req.Channel);
        var (ok, userId, error) = _otpService.Verify(OtpPurpose, channel, req.Identifier.Trim(), req.Code);
        if (!ok || string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { message = error ?? "رمز التحقق غير صالح." });

        var resetToken = _otpService.IssueOneTimeToken(ResetTokenPurpose, userId, TimeSpan.FromMinutes(10));
        return Ok(new { resetToken });
    }

    [HttpPost("reset")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Reset([FromBody] ResetPasswordRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ResetToken) || string.IsNullOrWhiteSpace(req.NewPassword))
            return BadRequest(new { message = "رمز الاستعادة وكلمة المرور الجديدة مطلوبان." });

        var userId = _otpService.ConsumeOneTimeToken(ResetTokenPurpose, req.ResetToken);
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { message = "انتهت صلاحية جلسة استعادة كلمة المرور. يرجى إعادة المحاولة." });

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return BadRequest(new { message = "الحساب غير موجود." });

        var identityResetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, identityResetToken, req.NewPassword);
        if (!result.Succeeded)
            return BadRequest(new { message = string.Join(" ", result.Errors.Select(e => e.Description)) });

        await _tokenService.RevokeAllUserTokensAsync(user.Id, ct);
        return Ok(new { message = "تم تغيير كلمة المرور بنجاح. يمكنك تسجيل الدخول الآن." });
    }

    private async Task<ApplicationUser?> FindUserByChannelAsync(string channel, string identifier)
    {
        if (channel == "phone")
        {
            var normalized = NormalizePhone(identifier);
            return await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber != null &&
                    (u.PhoneNumber == identifier || u.PhoneNumber == normalized));
        }

        return await _userManager.FindByEmailAsync(identifier.ToLowerInvariant());
    }

    private static string NormalizeChannel(string? channel)
        => string.Equals(channel, "phone", StringComparison.OrdinalIgnoreCase) ? "phone" : "email";

    private static string NormalizePhone(string phone)
        => phone.Replace(" ", string.Empty).Replace("-", string.Empty).Trim();
}
