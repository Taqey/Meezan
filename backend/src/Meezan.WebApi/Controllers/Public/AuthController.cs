using System.Security.Claims;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Identity;
using Meezan.Infrastructure.Persistence;
using Meezan.WebApi.Auth;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;
    private readonly IJwtTokenService _jwt;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext db,
        IJwtTokenService jwt)
    {
        _userManager = userManager;
        _db = db;
        _jwt = jwt;
    }

    public sealed record RegisterRequest(string Email, string Password, string FullName);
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

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = string.IsNullOrWhiteSpace(req.FullName) ? email.Split('@')[0] : req.FullName.Trim()
        };

        var create = await _userManager.CreateAsync(user, req.Password);
        if (!create.Succeeded)
            return BadRequest(new { message = string.Join(" ", create.Errors.Select(e => e.Description)) });

        await _userManager.AddToRoleAsync(user, IdentitySeeder.RoleUser);
        var roles = await _userManager.GetRolesAsync(user);

        return Ok(await IssueTokensAsync(user, roles, ct));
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
        var roles = await _userManager.GetRolesAsync(user);
        return Ok(await IssueTokensAsync(user, roles, ct));
    }

    [HttpPost("refresh")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.RefreshToken))
            return BadRequest(new { message = "RefreshToken مطلوب." });

        var hash = _jwt.HashToken(req.RefreshToken);
        var existing = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (existing is null)
            return Unauthorized(new { message = "رمز التجديد غير صالح." });

        // Reuse detection: if a previously revoked token is replayed, revoke all active tokens for that user.
        if (existing.IsRevoked)
        {
            var userTokens = await _db.RefreshTokens
                .Where(t => t.UserId == existing.UserId && t.RevokedAtUtc == null)
                .ToListAsync(ct);
            foreach (var t in userTokens) t.RevokedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return Unauthorized(new { message = "تم اكتشاف إعادة استخدام رمز منتهي. يرجى تسجيل الدخول مجدداً." });
        }

        if (existing.IsExpired)
            return Unauthorized(new { message = "انتهت صلاحية الجلسة. يرجى تسجيل الدخول مجدداً." });

        var user = await _userManager.FindByIdAsync(existing.UserId);
        if (user is null)
            return Unauthorized(new { message = "الحساب غير موجود." });

        var (plainNew, hashNew, expNew) = _jwt.CreateRefreshToken();
        existing.RevokedAtUtc = DateTime.UtcNow;
        existing.ReplacedByTokenHash = hashNew;

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = hashNew,
            ExpiresAtUtc = expNew
        });
        await _db.SaveChangesAsync(ct);

        var roles = await _userManager.GetRolesAsync(user);
        var (accessToken, accessExp) = _jwt.CreateAccessToken(user, roles);

        return Ok(new
        {
            accessToken,
            expiresAtUtc = accessExp,
            refreshToken = plainNew,
            refreshExpiresAtUtc = expNew,
            user = new { id = user.Id, email = user.Email, fullName = user.FullName, roles }
        });
    }

    [HttpPost("logout")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest req, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(req.RefreshToken))
        {
            var hash = _jwt.HashToken(req.RefreshToken);
            var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
            if (token is not null && token.RevokedAtUtc is null)
            {
                token.RevokedAtUtc = DateTime.UtcNow;
                await _db.SaveChangesAsync(ct);
            }
        }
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

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new { id = user.Id, email = user.Email, fullName = user.FullName, roles });
    }

    private async Task<object> IssueTokensAsync(ApplicationUser user, IList<string> roles, CancellationToken ct)
    {
        var (accessToken, accessExp) = _jwt.CreateAccessToken(user, roles);
        var (plainRefresh, hashRefresh, refreshExp) = _jwt.CreateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = hashRefresh,
            ExpiresAtUtc = refreshExp
        });
        await _db.SaveChangesAsync(ct);

        return new
        {
            accessToken,
            expiresAtUtc = accessExp,
            refreshToken = plainRefresh,
            refreshExpiresAtUtc = refreshExp,
            user = new { id = user.Id, email = user.Email, fullName = user.FullName, roles }
        };
    }
}
