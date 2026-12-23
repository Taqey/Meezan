using Microsoft.AspNetCore.Identity;

namespace Meezan.Infrastructure.Persistence.Sql.Identity;

/// <summary>The account itself. Personal details live in their own table.</summary>
public sealed class MeezanUser : IdentityUser
{
    public DateTime CreatedAt { get; set; }
}
