using System.Security.Claims;
using Meezan.Infrastructure.Identity;
using Meezan.Infrastructure.Identity;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/auth/2fa")]
public class TwoFactorController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITwoFactorService _twoFactorService;
    private readonly IAuthTokenService _tokenService;

    public TwoFactorController(
        UserManager<ApplicationUser> userManager,
        ITwoFactorService twoFactorService,
        IAuthTokenService tokenService)
    {
        _userManager = userManager;
        _twoFactorService = twoFactorService;
        _tokenService = tokenService;
    }

    public sealed record EnableTwoFactorRequest(string Code);
    public sealed record DisableTwoFactorRequest(string? Password, string? Code);
    public sealed record VerifyLoginTwoFactorRequest(string ChallengeToken, string Code, string? Method = "totp");
    public sealed record SendLoginOtpRequest(string ChallengeToken, string Channel = "email");

    [Authorize]
    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();
        return Ok(new
        {
            twoFactorEnabled = user.TwoFactorEnabled,
            hasPhone = !string.IsNullOrWhiteSpace(user.PhoneNumber)
        });
    }

    [Authorize]
    [HttpPost("setup")]
    public async Task<IActionResult> Setup()
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();
        var setup = await _twoFactorService.GetOrCreateSetupAsync(user);
        return Ok(setup);
    }

    [Authorize]
    [HttpPost("enable")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Enable([FromBody] EnableTwoFactorRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code))
            return BadRequest(new { message = "يرجى إدخال رمز التحقق المكون من 6 أرقام." });

        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var (ok, err) = await _twoFactorService.EnableAsync(user, req.Code);
        if (!ok) return BadRequest(new { message = err });

        return Ok(new { twoFactorEnabled = true, message = "تم تفعيل المصادقة الثنائية (2FA) لحسابك." });
    }

    [Authorize]
    [HttpPost("disable")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Disable([FromBody] DisableTwoFactorRequest req)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var (ok, err) = await _twoFactorService.DisableAsync(user, req.Password, req.Code);
        if (!ok) return BadRequest(new { message = err });

        return Ok(new { twoFactorEnabled = false, message = "تم إيقاف المصادقة الثنائية لحسابك." });
    }

    [HttpPost("verify-login")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> VerifyLogin([FromBody] VerifyLoginTwoFactorRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ChallengeToken) || string.IsNullOrWhiteSpace(req.Code))
            return BadRequest(new { message = "جلسة التحقق ورمز 2FA مطلوبان." });

        var (valid, user, err) = await _twoFactorService.VerifyLoginChallengeAsync(req.ChallengeToken, req.Code, req.Method);
        if (!valid || user is null)
            return Unauthorized(new { message = err ?? "رمز التحقق غير صحيح." });

        var session = await _tokenService.IssueSessionAsync(user, ct);
        return Ok(session);
    }

    [HttpPost("send-login-otp")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> SendLoginOtp([FromBody] SendLoginOtpRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ChallengeToken))
            return BadRequest(new { message = "ChallengeToken مطلوب." });

        var (sent, delivery, err) = await _twoFactorService.SendLoginOtpAsync(req.ChallengeToken, req.Channel, ct);
        if (!sent) return BadRequest(new { message = err ?? "تعذر إرسال رمز التحقق." });

        // Re-issue fresh challenge token so verify-login can consume it cleanly.
        return Ok(new
        {
            sent = true,
            delivered = delivery?.Delivered ?? false,
            devPreviewCode = delivery?.DevPreviewCode
        });
    }

    private async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return string.IsNullOrWhiteSpace(userId) ? null : await _userManager.FindByIdAsync(userId);
    }
}
