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
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IAuthTokenService _tokenService;
    private readonly ITwoFactorService _twoFactorService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IAuthTokenService tokenService,
        ITwoFactorService twoFactorService,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _twoFactorService = twoFactorService;
        _logger = logger;
    }

    public sealed record RegisterRequest(string Email, string Password, string FullName, string? PhoneNumber = null);
    public sealed record LoginRequest(string Email, string Password);
    public sealed record RefreshRequest(string RefreshToken);
    public sealed record LogoutRequest(string? RefreshToken);

    [HttpPost("register")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { message = "البريد الإلكتروني وكلمة المرور مطلوبان." });

        var email = req.Email.Trim().ToLowerInvariant();
        if (await _userManager.FindByEmailAsync(email) is not null)
            return Conflict(new { message = "هذا البريد الإلكتروني مسجل بالفعل." });

        var phone = string.IsNullOrWhiteSpace(req.PhoneNumber) ? null : req.PhoneNumber.Trim();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            PhoneNumber = phone,
            PhoneNumberConfirmed = !string.IsNullOrWhiteSpace(phone),
            FullName = string.IsNullOrWhiteSpace(req.FullName) ? email.Split('@')[0] : req.FullName.Trim()
        };

        var create = await _userManager.CreateAsync(user, req.Password);
        if (!create.Succeeded)
            return BadRequest(new { message = TranslateIdentityErrors(create.Errors) });

        if (!await _roleManager.RoleExistsAsync(IdentitySeeder.RoleUser))
        {
            await _roleManager.CreateAsync(new IdentityRole(IdentitySeeder.RoleUser));
        }

        var roleRes = await _userManager.AddToRoleAsync(user, IdentitySeeder.RoleUser);
        if (!roleRes.Succeeded)
        {
            _logger.LogWarning("Could not assign User role to {Email}: {Errors}",
                email, string.Join("; ", roleRes.Errors.Select(e => e.Description)));
        }

        var session = await _tokenService.IssueSessionAsync(user, ct);
        return Ok(session);
    }

    [HttpPost("login")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { message = "البريد الإلكتروني وكلمة المرور مطلوبان." });

        var email = req.Email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            return Unauthorized(new { message = "بيانات الدخول غير صحيحة." });

        if (await _userManager.IsLockedOutAsync(user))
            return StatusCode(StatusCodes.Status429TooManyRequests, new { message = "تم قفل الحساب مؤقتاً بسبب محاولات دخول فاشلة متكررة. حاول مرة أخرى بعد 15 دقيقة." });

        if (!await _userManager.CheckPasswordAsync(user, req.Password))
        {
            await _userManager.AccessFailedAsync(user);
            return Unauthorized(new { message = "بيانات الدخول غير صحيحة." });
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        if (user.TwoFactorEnabled)
        {
            var challengeToken = _twoFactorService.CreateLoginChallenge(user);
            return Ok(new
            {
                requiresTwoFactor = true,
                challengeToken,
                hasPhone = !string.IsNullOrWhiteSpace(user.PhoneNumber),
                hasEmail = !string.IsNullOrWhiteSpace(user.Email)
            });
        }

        var session = await _tokenService.IssueSessionAsync(user, ct);
        return Ok(session);
    }

    [HttpPost("refresh")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.RefreshToken))
            return BadRequest(new { message = "RefreshToken مطلوب." });

        var (session, error, unauthorized) = await _tokenService.RefreshAsync(req.RefreshToken, ct);
        if (session is null)
            return unauthorized ? Unauthorized(new { message = error }) : BadRequest(new { message = error });

        return Ok(session);
    }

    [HttpPost("logout")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest req, CancellationToken ct)
    {
        await _tokenService.RevokeRefreshTokenAsync(req.RefreshToken, ct);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Unauthorized();

        var dto = await _tokenService.BuildUserDtoAsync(user);
        return Ok(dto);
    }

    private static string TranslateIdentityErrors(IEnumerable<IdentityError> errors)
    {
        var mapped = errors.Select(e => e.Code switch
        {
            "DuplicateEmail" or "DuplicateUserName" => "هذا البريد الإلكتروني مسجل بالفعل.",
            "InvalidEmail" => "صيغة البريد الإلكتروني غير صحيحة.",
            "PasswordTooShort" => "كلمة المرور يجب أن تكون 8 أحرف على الأقل.",
            "PasswordRequiresDigit" => "كلمة المرور يجب أن تحتوي على رقم واحد على الأقل.",
            "PasswordRequiresLower" => "كلمة المرور يجب أن تحتوي على حرف إنجليزي صغير على الأقل.",
            _ => e.Description
        });
        return string.Join(" ", mapped);
    }
}
