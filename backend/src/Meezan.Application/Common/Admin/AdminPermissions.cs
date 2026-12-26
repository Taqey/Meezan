namespace Meezan.Application.Common.Admin;

/// <summary>Role-to-permission mapping for the 5 admin roles (treating legacy Admin as SuperAdmin).</summary>
public static class AdminPermissions
{
    public const string SuperAdmin = "SuperAdmin";
    public const string LegacyAdmin = "Admin";
    public const string MarketOps = "MarketOps";
    public const string SupportCrm = "SupportCRM";
    public const string ContentEditor = "ContentEditor";
    public const string Analyst = "Analyst";
    public const string StandardUser = "User";

    public static readonly IReadOnlyList<string> AdminRoles =
    [
        SuperAdmin,
        LegacyAdmin,
        MarketOps,
        SupportCrm,
        ContentEditor,
        Analyst
    ];

    public static readonly IReadOnlyList<string> AssignableRoles =
    [
        StandardUser,
        SuperAdmin,
        MarketOps,
        SupportCrm,
        ContentEditor,
        Analyst
    ];

    private static readonly IReadOnlyDictionary<string, string[]> RolePermissions = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    {
        [SuperAdmin] =
        [
            "overview.read",
            "jobs.run",
            "market.write",
            "users.read",
            "users.manage",
            "support.read",
            "support.manage",
            "content.write",
            "audit.read",
            "system.manage"
        ],
        [LegacyAdmin] =
        [
            "overview.read",
            "jobs.run",
            "market.write",
            "users.read",
            "users.manage",
            "support.read",
            "support.manage",
            "content.write",
            "audit.read",
            "system.manage"
        ],
        [MarketOps] =
        [
            "overview.read",
            "jobs.run",
            "market.write",
            "audit.read"
        ],
        [SupportCrm] =
        [
            "overview.read",
            "users.read",
            "users.manage",
            "support.read",
            "support.manage",
            "audit.read"
        ],
        [ContentEditor] =
        [
            "overview.read",
            "content.write",
            "audit.read"
        ],
        [Analyst] =
        [
            "overview.read",
            "users.read",
            "support.read",
            "audit.read"
        ]
    };

    public static string PrimaryRole(IReadOnlyList<string> roles)
    {
        if (roles.Any(r => r.Equals(SuperAdmin, StringComparison.OrdinalIgnoreCase) || r.Equals(LegacyAdmin, StringComparison.OrdinalIgnoreCase)))
            return SuperAdmin;
        foreach (var candidate in new[] { MarketOps, SupportCrm, ContentEditor, Analyst })
        {
            if (roles.Any(r => r.Equals(candidate, StringComparison.OrdinalIgnoreCase)))
                return candidate;
        }

        return StandardUser;
    }

    public static IReadOnlyList<string> Resolve(IReadOnlyList<string> roles)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var role in roles)
        {
            if (RolePermissions.TryGetValue(role, out var perms))
            {
                foreach (var p in perms) set.Add(p);
            }
        }

        return [.. set.OrderBy(x => x, StringComparer.Ordinal)];
    }

    public static bool IsAssignableRole(string? role) =>
        !string.IsNullOrWhiteSpace(role) && AssignableRoles.Any(r => r.Equals(role.Trim(), StringComparison.OrdinalIgnoreCase));

    public static string NormalizeAssignableRole(string role) =>
        AssignableRoles.First(r => r.Equals(role.Trim(), StringComparison.OrdinalIgnoreCase));
}
