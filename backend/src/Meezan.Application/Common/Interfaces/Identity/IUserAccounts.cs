using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Common.Interfaces.Identity;

/// <summary>Passwords, codes and two-step verification, on ASP.NET Identity.</summary>
public interface IUserAccounts
{
    Task<AccountUser?> FindByEmailAsync(string email);
    Task<AccountUser?> FindByIdAsync(string userId);
    Task<AccountUser?> FindByGoogleAsync(string subject);
    Task<IReadOnlyList<string>> GetRolesAsync(string userId);

    /// <summary>Saves at once, inside the current transaction when there is one.</summary>
    Task<AccountUser> CreateAsync(string email, string password);

    /// <summary>A confirmed account without a password. One can be set later through the forgotten password steps.</summary>
    Task<AccountUser> CreateWithGoogleAsync(string email, string subject);
    Task LinkGoogleAsync(string userId, string subject);

    Task<SecretCheck> CheckPasswordAsync(string userId, string password);
    Task<bool> ChangePasswordAsync(string userId, string current, string next);

    Task<string> CreateEmailCodeAsync(string userId, EmailCodePurpose purpose);
    Task<SecretCheck> CheckEmailCodeAsync(string userId, EmailCodePurpose purpose, string code);
    Task ConfirmEmailAsync(string userId);

    Task<string> CreateResetTokenAsync(string userId);

    /// <summary>False when the token is wrong, used or expired.</summary>
    Task<bool> ResetPasswordAsync(string userId, string resetToken, string password);

    /// <summary>A new secret for the authenticator app. It replaces one that was never confirmed.</summary>
    Task<string> CreateAuthenticatorKeyAsync(string userId);
    Task<SecretCheck> CheckAuthenticatorCodeAsync(string userId, string code);
    Task SetTwoFactorAsync(string userId, bool isOn);
    Task<bool> SetSuspendedAsync(string userId, bool suspended);
    Task<string?> SetRoleAsync(string userId, string role);
}
