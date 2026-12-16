using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Identity;

public sealed record AuthSessionDto(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshExpiresAtUtc,
    AuthUserDto User);

public sealed record AuthUserDto(
    string Id,
    string Email,
    string FullName,
    IList<string> Roles,
    bool TwoFactorEnabled,
    string? PhoneNumber);

public interface IAuthTokenService
{
    Task<AuthSessionDto> IssueSessionAsync(ApplicationUser user, CancellationToken ct);
    Task<(AuthSessionDto? Session, string? ErrorMessage, bool Unauthorized)> RefreshAsync(string refreshToken, CancellationToken ct);
    Task RevokeRefreshTokenAsync(string? refreshToken, CancellationToken ct);
    Task RevokeAllUserTokensAsync(string userId, CancellationToken ct);
    Task<AuthUserDto> BuildUserDtoAsync(ApplicationUser user);
}

public sealed class AuthTokenService : IAuthTokenService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;
    private readonly IJwtTokenService _jwt;

    public AuthTokenService(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext db,
        IJwtTokenService jwt)
    {
        _userManager = userManager;
        _db = db;
        _jwt = jwt;
    }

    public async Task<AuthSessionDto> IssueSessionAsync(ApplicationUser user, CancellationToken ct)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var (accessToken, accessExp) = _jwt.CreateAccessToken(user, roles);
        var (plainRefresh, hashRefresh, refreshExp) = _jwt.CreateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = hashRefresh,
            ExpiresAtUtc = refreshExp
        });
        await _db.SaveChangesAsync(ct);

        var dto = new AuthUserDto(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles,
            user.TwoFactorEnabled,
            user.PhoneNumber);

        return new AuthSessionDto(accessToken, accessExp, plainRefresh, refreshExp, dto);
    }

    public async Task<(AuthSessionDto? Session, string? ErrorMessage, bool Unauthorized)> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var hash = _jwt.HashToken(refreshToken);
        var existing = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (existing is null)
            return (null, "رمز التجديد غير صالح.", true);

        if (existing.IsRevoked)
        {
            await RevokeAllUserTokensAsync(existing.UserId, ct);
            return (null, "تم اكتشاف إعادة استخدام رمز منتهي. يرجى تسجيل الدخول مجدداً.", true);
        }

        if (existing.IsExpired)
            return (null, "انتهت صلاحية الجلسة. يرجى تسجيل الدخول مجدداً.", true);

        var user = await _userManager.FindByIdAsync(existing.UserId);
        if (user is null)
            return (null, "الحساب غير موجود.", true);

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
        var dto = new AuthUserDto(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles,
            user.TwoFactorEnabled,
            user.PhoneNumber);

        return (new AuthSessionDto(accessToken, accessExp, plainNew, expNew, dto), null, false);
    }

    public async Task RevokeRefreshTokenAsync(string? refreshToken, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return;
        var hash = _jwt.HashToken(refreshToken);
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (token is not null && token.RevokedAtUtc is null)
        {
            token.RevokedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task RevokeAllUserTokensAsync(string userId, CancellationToken ct)
    {
        var userTokens = await _db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAtUtc == null)
            .ToListAsync(ct);
        if (userTokens.Count == 0) return;

        var now = DateTime.UtcNow;
        foreach (var t in userTokens) t.RevokedAtUtc = now;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<AuthUserDto> BuildUserDtoAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return new AuthUserDto(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles,
            user.TwoFactorEnabled,
            user.PhoneNumber);
    }
}
