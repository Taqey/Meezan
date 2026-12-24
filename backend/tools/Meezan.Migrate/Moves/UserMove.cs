using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Infrastructure.Persistence.Sql.Identity;
using Meezan.Migrate.Old;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Migrate.Moves;

/// <summary>Accounts with their password hash, roles, outside sign-ins and authenticator key. Sessions are not moved: everyone signs in once.</summary>
internal sealed class UserMove(MeezanDbContext context, MoveReport report)
{
    private const string AuthenticatorProvider = "[AspNetUserStore]";
    private const string AuthenticatorKey = "AuthenticatorKey";

    /// <summary>The ids added now. Only their rows move, so a second run never repeats a user's money.</summary>
    public async Task<HashSet<string>> RunAsync(OldDatabase old, CancellationToken cancellationToken)
    {
        var known = await context.Users.Select(x => new { x.Id, x.NormalizedEmail }).ToListAsync(cancellationToken);
        var (ids, emails, added) = (known.Select(x => x.Id).ToHashSet(), known.Select(x => x.NormalizedEmail).OfType<string>().ToHashSet(), new HashSet<string>());
        foreach (var user in old.Users)
        {
            if (ids.Contains(user.Id)) continue;
            if (user.NormalizedEmail is not { Length: > 0 } email || !emails.Add(email))
            {
                report.Leave($"User {user.Id}: no email, or another account has it.");
                continue;
            }

            context.Users.Add(ToUser(user));
            added.Add(user.Id);
            report.Count("users");
            report.Leave($"User {user.Id}: the old site never asked for gender and birth year, so the app must ask for personal details and the terms at the first sign-in.");
        }

        await AddRolesAsync(old, added, cancellationToken);
        foreach (var login in old.Logins.Where(x => added.Contains(x.UserId)))
        {
            context.UserLogins.Add(new IdentityUserLogin<string> { UserId = login.UserId, LoginProvider = login.LoginProvider, ProviderKey = login.ProviderKey, ProviderDisplayName = login.ProviderDisplayName });
            report.Count("outside sign-ins");
        }

        foreach (var token in old.Tokens.Where(x => added.Contains(x.UserId) && x is { LoginProvider: AuthenticatorProvider, Name: AuthenticatorKey }))
        {
            context.UserTokens.Add(new IdentityUserToken<string> { UserId = token.UserId, LoginProvider = token.LoginProvider, Name = token.Name, Value = token.Value });
            report.Count("authenticator keys");
        }

        return added;
    }

    private async Task AddRolesAsync(OldDatabase old, HashSet<string> added, CancellationToken cancellationToken)
    {
        var roles = await context.Roles.ToDictionaryAsync(x => x.NormalizedName!, x => x.Id, cancellationToken);
        foreach (var membership in old.Roles.Where(x => added.Contains(x.UserId)))
        {
            var name = membership.Role.ToUpperInvariant();
            if (!roles.TryGetValue(name, out var roleId))
            {
                var role = new IdentityRole(membership.Role) { NormalizedName = name };
                context.Roles.Add(role);
                roles[name] = roleId = role.Id;
            }

            context.UserRoles.Add(new IdentityUserRole<string> { UserId = membership.UserId, RoleId = roleId });
            report.Count("role memberships");
        }
    }

    private static MeezanUser ToUser(OldUser user) => new()
    {
        Id = user.Id,
        UserName = user.UserName,
        NormalizedUserName = user.NormalizedUserName,
        Email = user.Email,
        NormalizedEmail = user.NormalizedEmail,
        EmailConfirmed = user.EmailConfirmed,
        PasswordHash = user.PasswordHash,
        SecurityStamp = user.SecurityStamp,
        ConcurrencyStamp = user.ConcurrencyStamp,
        PhoneNumber = user.PhoneNumber,
        PhoneNumberConfirmed = user.PhoneNumberConfirmed,
        TwoFactorEnabled = user.TwoFactorEnabled,
        LockoutEnd = user.LockoutEnd,
        LockoutEnabled = user.LockoutEnabled,
        AccessFailedCount = user.AccessFailedCount,
        CreatedAt = user.CreatedAtUtc
    };
}
