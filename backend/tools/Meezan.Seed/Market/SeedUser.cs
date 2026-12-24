using Meezan.Application.Common.Interfaces.Security;

namespace Meezan.Seed.Market;

/// <summary>Nobody is signed in; the audit record says the system did it.</summary>
internal sealed class SeedUser : ICurrentUser
{
    public string? UserId => null;
    public string? UserName => null;
    public bool IsAuthenticated => false;
}
