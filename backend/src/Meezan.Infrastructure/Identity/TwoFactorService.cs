using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Meezan.Infrastructure.Identity;

public sealed record TwoFactorSetupDto(string SharedKey, string AuthenticatorUri, bool TwoFactorEnabled);

public interface ITwoFactorService
{
    Task<TwoFactorSetupDto> GetOrCreateSetupAsync(ApplicationUser user);
    Task<(bool Success, string? ErrorMessage)> EnableAsync(ApplicationUser user, string code);
    Task<(bool Success, string? ErrorMessage)> DisableAsync(ApplicationUser user, string? password, string? code);
    string CreateLoginChallenge(ApplicationUser user);
    Task<(bool Valid, ApplicationUser? User, string? ErrorMessage)> VerifyLoginChallengeAsync(string challengeToken, string code, string? method);
    Task<(bool Sent, OtpDeliveryResult? Delivery, string? ErrorMessage)> SendLoginOtpAsync(string challengeToken, string channel, CancellationToken ct);
}

public sealed class TwoFactorService : ITwoFactorService
{
    private const string ChallengePurpose = "2fa-challenge";
    private const string LoginOtpPurpose = "2fa-login";
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IOtpService _otpService;
    private readonly IOtpDeliveryService _delivery;

    public TwoFactorService(
        UserManager<ApplicationUser> userManager,
        IOtpService otpService,
        IOtpDeliveryService delivery)
    {
        _userManager = userManager;
        _otpService = otpService;
        _delivery = delivery;
    }

    public async Task<TwoFactorSetupDto> GetOrCreateSetupAsync(ApplicationUser user)
    {
        var key = await _userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrEmpty(key))
        {
            await _userManager.ResetAuthenticatorKeyAsync(user);
            key = await _userManager.GetAuthenticatorKeyAsync(user);
        }

        var email = Uri.EscapeDataString(user.Email ?? user.UserName ?? "user");
        var issuer = Uri.EscapeDataString("Meezan");
        var uri = $"otpauth://totp/{issuer}:{email}?secret={key}&issuer={issuer}&digits=6";

        return new TwoFactorSetupDto(FormatKey(key ?? string.Empty), uri, user.TwoFactorEnabled);
    }

    public async Task<(bool Success, string? ErrorMessage)> EnableAsync(ApplicationUser user, string code)
    {
        var cleanCode = NormalizeCode(code);
        var valid = await _userManager.VerifyTwoFactorTokenAsync(
            user, _userManager.Options.Tokens.AuthenticatorTokenProvider, cleanCode);

        if (!valid)
            return (false, "رمز تطبيق المصادقة غير صحيح. تأكد من تطابق الوقت على جهازك.");

        var res = await _userManager.SetTwoFactorEnabledAsync(user, true);
        if (!res.Succeeded)
            return (false, string.Join(" ", res.Errors.Select(e => e.Description)));

        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> DisableAsync(ApplicationUser user, string? password, string? code)
    {
        var verified = false;

        if (!string.IsNullOrWhiteSpace(password))
        {
            verified = await _userManager.CheckPasswordAsync(user, password);
        }

        if (!verified && !string.IsNullOrWhiteSpace(code))
        {
            verified = await _userManager.VerifyTwoFactorTokenAsync(
                user, _userManager.Options.Tokens.AuthenticatorTokenProvider, NormalizeCode(code));
        }

        if (!verified)
            return (false, "يرجى إدخال كلمة المرور أو رمز المصادقة الصحيح لإلغاء التفعيل.");

        var res = await _userManager.SetTwoFactorEnabledAsync(user, false);
        if (!res.Succeeded)
            return (false, string.Join(" ", res.Errors.Select(e => e.Description)));

        return (true, null);
    }

    public string CreateLoginChallenge(ApplicationUser user)
        => _otpService.IssueOneTimeToken(ChallengePurpose, user.Id, TimeSpan.FromMinutes(5));

    public async Task<(bool Valid, ApplicationUser? User, string? ErrorMessage)> VerifyLoginChallengeAsync(
        string challengeToken,
        string code,
        string? method)
    {
        var userId = _otpService.PeekOneTimeToken(ChallengePurpose, challengeToken);
        if (string.IsNullOrWhiteSpace(userId))
            return (false, null, "انتهت صلاحية جلسة التحقق الثنائي. يرجى تسجيل الدخول مجدداً.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return (false, null, "الحساب غير موجود.");

        var cleanCode = NormalizeCode(code);
        var isTotp = string.IsNullOrWhiteSpace(method) || string.Equals(method, "totp", StringComparison.OrdinalIgnoreCase);

        if (isTotp)
        {
            var validTotp = await _userManager.VerifyTwoFactorTokenAsync(
                user, _userManager.Options.Tokens.AuthenticatorTokenProvider, cleanCode);
            if (validTotp)
            {
                _otpService.ConsumeOneTimeToken(ChallengePurpose, challengeToken);
                return (true, user, null);
            }
        }

        var channel = string.Equals(method, "phone", StringComparison.OrdinalIgnoreCase) ? "phone" : "email";
        var identifier = channel == "phone" ? (user.PhoneNumber ?? string.Empty) : (user.Email ?? string.Empty);
        if (!string.IsNullOrWhiteSpace(identifier))
        {
            var (otpOk, otpUserId, _) = _otpService.Verify(LoginOtpPurpose, channel, identifier, cleanCode);
            if (otpOk && otpUserId == user.Id)
            {
                _otpService.ConsumeOneTimeToken(ChallengePurpose, challengeToken);
                return (true, user, null);
            }
        }

        return (false, null, "رمز التحقق غير صحيح.");
    }

    public async Task<(bool Sent, OtpDeliveryResult? Delivery, string? ErrorMessage)> SendLoginOtpAsync(
        string challengeToken,
        string channel,
        CancellationToken ct)
    {
        var userId = _otpService.PeekOneTimeToken(ChallengePurpose, challengeToken);
        if (string.IsNullOrWhiteSpace(userId))
            return (false, null, "انتهت صلاحية جلسة التحقق الثنائي. يرجى تسجيل الدخول مجدداً.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return (false, null, "الحساب غير موجود.");

        var normalizedChannel = string.Equals(channel, "phone", StringComparison.OrdinalIgnoreCase) ? "phone" : "email";
        var destination = normalizedChannel == "phone" ? user.PhoneNumber : user.Email;
        if (string.IsNullOrWhiteSpace(destination))
            return (false, null, normalizedChannel == "phone"
                ? "لا يوجد رقم هاتف مسجل لهذا الحساب."
                : "لا يوجد بريد إلكتروني مسجل لهذا الحساب.");

        var code = _otpService.GenerateAndStore(LoginOtpPurpose, normalizedChannel, destination, user.Id);
        var delivery = await _delivery.SendOtpAsync(normalizedChannel, destination, code, "تسجيل الدخول الثنائي", ct);
        return (true, delivery, null);
    }

    private static string NormalizeCode(string code)
        => code.Replace(" ", string.Empty).Replace("-", string.Empty).Trim();

    private static string FormatKey(string unformattedKey)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < unformattedKey.Length; i++)
        {
            if (i > 0 && i % 4 == 0) sb.Append(' ');
            sb.Append(char.ToLowerInvariant(unformattedKey[i]));
        }
        return sb.ToString();
    }
}
