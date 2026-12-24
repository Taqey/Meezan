using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Common.Helpers;

public static class GoogleJoin
{
    /// <summary>Joins the confirmed account of this email, or creates one. Runs inside a transaction.</summary>
    public static async Task<AccountUser> RunAsync(IUnitOfWork work, IUserAccounts accounts, AccountUser? known, GoogleProfile profile, CancellationToken cancellationToken)
    {
        if (known is { EmailConfirmed: true })
        {
            await accounts.LinkGoogleAsync(known.Id, profile.Subject);
            return known;
        }

        // Nobody proved they own the email before, so that attempt and its password are dropped.
        if (known is not null) await work.Accounts.DeleteUserAsync(known.Id, cancellationToken);
        return await accounts.CreateWithGoogleAsync(profile.Email, profile.Subject);
    }
}
