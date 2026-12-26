using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Features.Auth.Common.Models;
using Meezan.Infrastructure.Persistence.Sql.Identity;
using Microsoft.AspNetCore.Identity;

namespace Meezan.Infrastructure.Identity;

internal sealed class UserAccounts(UserManager<MeezanUser> users, RoleManager<IdentityRole> roles, TimeProvider time) : IUserAccounts
{
    /// <summary>The name the old site stored, so accounts moved from it keep working.</summary>
    private const string Google = "Google";

    public async Task<AccountUser?> FindByEmailAsync(string email) => ToAccount(await users.FindByEmailAsync(email.Trim()));

    public async Task<AccountUser?> FindByIdAsync(string userId) => ToAccount(await users.FindByIdAsync(userId));

    public async Task<AccountUser?> FindByGoogleAsync(string subject) => ToAccount(await users.FindByLoginAsync(Google, subject));

    public async Task<IReadOnlyList<string>> GetRolesAsync(string userId) => [.. await users.GetRolesAsync(await GetAsync(userId))];

    public async Task<AccountUser> CreateAsync(string email, string password)
    {
        var user = new MeezanUser { UserName = email.Trim(), Email = email.Trim(), CreatedAt = time.GetUtcNow().UtcDateTime };
        Require(await users.CreateAsync(user, password));
        return ToAccount(user)!;
    }

    public async Task<AccountUser> CreateWithGoogleAsync(string email, string subject)
    {
        var user = new MeezanUser { UserName = email.Trim(), Email = email.Trim(), EmailConfirmed = true, CreatedAt = time.GetUtcNow().UtcDateTime };
        Require(await users.CreateAsync(user));
        Require(await users.AddLoginAsync(user, Login(subject)));
        return ToAccount(user)!;
    }

    public async Task LinkGoogleAsync(string userId, string subject) => Require(await users.AddLoginAsync(await GetAsync(userId), Login(subject)));

    public async Task<SecretCheck> CheckPasswordAsync(string userId, string password) =>
        await CheckAsync(userId, user => users.CheckPasswordAsync(user, password));

    public async Task<bool> ChangePasswordAsync(string userId, string current, string next) =>
        (await users.ChangePasswordAsync(await GetAsync(userId), current, next)).Succeeded;

    public async Task<string> CreateEmailCodeAsync(string userId, EmailCodePurpose purpose) =>
        await users.GenerateUserTokenAsync(await GetAsync(userId), TokenOptions.DefaultEmailProvider, purpose.ToString());

    public async Task<SecretCheck> CheckEmailCodeAsync(string userId, EmailCodePurpose purpose, string code) =>
        await CheckAsync(userId, user => users.VerifyUserTokenAsync(user, TokenOptions.DefaultEmailProvider, purpose.ToString(), code.Trim()));

    public async Task ConfirmEmailAsync(string userId)
    {
        var user = await GetAsync(userId);
        user.EmailConfirmed = true;
        // A new stamp makes the code useless from now on.
        Require(await users.UpdateSecurityStampAsync(user));
    }

    public async Task<string> CreateResetTokenAsync(string userId) => await users.GeneratePasswordResetTokenAsync(await GetAsync(userId));

    public async Task<bool> ResetPasswordAsync(string userId, string resetToken, string password)
    {
        var user = await GetAsync(userId);
        if (!(await users.ResetPasswordAsync(user, resetToken, password)).Succeeded) return false;
        Require(await users.SetLockoutEndDateAsync(user, null));
        return true;
    }

    public async Task<string> CreateAuthenticatorKeyAsync(string userId)
    {
        var user = await GetAsync(userId);
        Require(await users.ResetAuthenticatorKeyAsync(user));
        return await users.GetAuthenticatorKeyAsync(user) ?? throw new InvalidOperationException("The authenticator key was not saved.");
    }

    public async Task<SecretCheck> CheckAuthenticatorCodeAsync(string userId, string code) =>
        await CheckAsync(userId, user => users.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, code.Replace(" ", "")));

    public async Task SetTwoFactorAsync(string userId, bool isOn)
    {
        var user = await GetAsync(userId);
        Require(await users.SetTwoFactorEnabledAsync(user, isOn));
        if (!isOn) Require(await users.ResetAuthenticatorKeyAsync(user));
    }

    public async Task<bool> SetSuspendedAsync(string userId, bool suspended)
    {
        var user = await users.FindByIdAsync(userId);
        if (user is null) return false;
        if (suspended)
        {
            Require(await users.SetLockoutEnabledAsync(user, true));
            Require(await users.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue));
        }
        else
        {
            Require(await users.SetLockoutEndDateAsync(user, null));
            Require(await users.ResetAccessFailedCountAsync(user));
        }

        return true;
    }

    public async Task<string?> SetRoleAsync(string userId, string role)
    {
        var user = await users.FindByIdAsync(userId);
        if (user is null) return null;

        var currentRoles = await users.GetRolesAsync(user);
        var previous = AdminPermissions.PrimaryRole([.. currentRoles]);
        var removable = currentRoles.Where(r => AdminPermissions.AdminRoles.Any(a => a.Equals(r, StringComparison.OrdinalIgnoreCase))).ToList();
        if (removable.Count > 0) Require(await users.RemoveFromRolesAsync(user, removable));

        var normalized = AdminPermissions.NormalizeAssignableRole(role);
        if (!normalized.Equals(AdminPermissions.StandardUser, StringComparison.OrdinalIgnoreCase))
        {
            if (!await roles.RoleExistsAsync(normalized))
                Require(await roles.CreateAsync(new IdentityRole(normalized)));
            Require(await users.AddToRoleAsync(user, normalized));
        }

        return previous;
    }

    private async Task<SecretCheck> CheckAsync(string userId, Func<MeezanUser, Task<bool>> isValid)
    {
        var user = await GetAsync(userId);
        if (await users.IsLockedOutAsync(user)) return SecretCheck.LockedOut;
        if (await isValid(user))
        {
            await users.ResetAccessFailedCountAsync(user);
            return SecretCheck.Valid;
        }

        await users.AccessFailedAsync(user);
        return await users.IsLockedOutAsync(user) ? SecretCheck.LockedOut : SecretCheck.Wrong;
    }

    private async Task<MeezanUser> GetAsync(string userId) => await users.FindByIdAsync(userId) ?? throw new UnauthorizedAccessException("The account no longer exists.");

    private static UserLoginInfo Login(string subject) => new(Google, subject, Google);

    private static AccountUser? ToAccount(MeezanUser? user) => user is null ? null : new(user.Id, user.Email!, user.EmailConfirmed, user.TwoFactorEnabled);

    /// <summary>Input was validated before, so a failure here is a bug or a race. Codes only: descriptions may repeat the email.</summary>
    private static void Require(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException($"Identity refused the change: {string.Join(", ", result.Errors.Select(e => e.Code))}.");
    }
}
