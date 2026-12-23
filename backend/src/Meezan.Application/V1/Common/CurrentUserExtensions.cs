using Meezan.Application.Common.Interfaces.Security;

namespace Meezan.Application.V1.Common;

public static class CurrentUserExtensions
{
    /// <summary>For endpoints that need a signed-in user; authorization already ran.</summary>
    public static string RequiredId(this ICurrentUser user) => user.UserId ?? throw new UnauthorizedAccessException("The request has no user.");
}
