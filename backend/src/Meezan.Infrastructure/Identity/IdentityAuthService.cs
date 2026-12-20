using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Identity;

public sealed class IdentityAuthService : IIdentityAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IAuthTokenService _tokenService;
    private readonly ITwoFactorService _twoFactorService;
    private readonly ILogger<IdentityAuthService> _logger;

    public IdentityAuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IAuthTokenService tokenService,
        ITwoFactorService twoFactorService,
        ILogger<IdentityAuthService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _twoFactorService = twoFactorService;
        _logger = logger;
    }

    public async Task<AuthActionResult<AuthSessionResultDto>> RegisterAsync(
        string? email,
        string? password,
        string? fullName,
        string? phoneNumber,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return new(false, 400, null, "البريد الإلكتروني وكلمة المرور مطلوبان.");

        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (await _userManager.FindByEmailAsync(normalizedEmail) is not null)
            return new(false, 409, null, "هذا البريد الإلكتروني مسجل بالفعل.");

        var phone = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            EmailConfirmed = true,
            PhoneNumber = phone,
            PhoneNumberConfirmed = !string.IsNullOrWhiteSpace(phone),
            FullName = string.IsNullOrWhiteSpace(fullName) ? normalizedEmail.Split('@')[0] : fullName.Trim()
        };

        var create = await _userManager.CreateAsync(user, password);
        if (!create.Succeeded)
            return new(false, 400, null, TranslateIdentityErrors(create.Errors));

        if (!await _roleManager.RoleExistsAsync(IdentitySeeder.RoleUser))
            await _roleManager.CreateAsync(new IdentityRole(IdentitySeeder.RoleUser));

        var roleRes = await _userManager.AddToRoleAsync(user, IdentitySeeder.RoleUser);
        if (!roleRes.Succeeded)
        {
            _logger.LogWarning("Could not assign User role to {Email}: {Errors}",
                normalizedEmail, string.Join("; ", roleRes.Errors.Select(e => e.Description)));
        }

        var session = await _tokenService.IssueSessionAsync(user, cancellationToken);
        return new(true, 200, IdentityDtoMapper.ToSessionResultDto(session), null);
    }

    public async Task<AuthActionResult<LoginOutcomeDto>> LoginAsync(
        string? email,
        string? password,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return new(false, 400, null, "البريد الإلكتروني وكلمة المرور مطلوبان.");

        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(normalizedEmail);
        if (user is null)
            return new(false, 401, null, "بيانات الدخول غير صحيحة.");

        if (await _userManager.IsLockedOutAsync(user))
            return new(false, 429, null, "تم قفل الحساب مؤقتاً بسبب محاولات دخول فاشلة متكررة. حاول مرة أخرى بعد 15 دقيقة.");

        if (!await _userManager.CheckPasswordAsync(user, password))
        {
            await _userManager.AccessFailedAsync(user);
            return new(false, 401, null, "بيانات الدخول غير صحيحة.");
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        if (user.TwoFactorEnabled)
        {
            var challengeToken = _twoFactorService.CreateLoginChallenge(user);
            var challenge = new TwoFactorLoginChallengeDto(
                RequiresTwoFactor: true,
                ChallengeToken: challengeToken,
                HasPhone: !string.IsNullOrWhiteSpace(user.PhoneNumber),
                HasEmail: !string.IsNullOrWhiteSpace(user.Email));

            return new(true, 200, new LoginOutcomeDto(null, challenge), null);
        }

        var session = await _tokenService.IssueSessionAsync(user, cancellationToken);
        return new(true, 200, new LoginOutcomeDto(IdentityDtoMapper.ToSessionResultDto(session), null), null);
    }

    public async Task<AuthActionResult<AuthSessionResultDto>> RefreshAsync(
        string? refreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return new(false, 400, null, "RefreshToken مطلوب.");

        var (session, error, unauthorized) = await _tokenService.RefreshAsync(refreshToken, cancellationToken);
        if (session is null)
            return new(false, unauthorized ? 401 : 400, null, error);

        return new(true, 200, IdentityDtoMapper.ToSessionResultDto(session), null);
    }

    public Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken)
        => _tokenService.RevokeRefreshTokenAsync(refreshToken, cancellationToken);

    public async Task<AuthActionResult<AuthUserProfileDto>> GetCurrentUserAsync(string? userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return new(false, 401, null, null);

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return new(false, 401, null, null);

        var dto = await _tokenService.BuildUserDtoAsync(user);
        return new(true, 200, IdentityDtoMapper.ToProfileDto(dto), null);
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
