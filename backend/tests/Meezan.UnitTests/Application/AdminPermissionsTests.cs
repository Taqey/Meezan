using Meezan.Application.Common.Admin;

namespace Meezan.UnitTests.Application;

public sealed class AdminPermissionsTests
{
    [Fact]
    public void Legacy_admin_maps_to_super_admin_with_full_permissions()
    {
        var primary = AdminPermissions.PrimaryRole(["Admin"]);
        var perms = AdminPermissions.Resolve(["Admin"]);

        Assert.Equal("SuperAdmin", primary);
        Assert.Contains("overview.read", perms);
        Assert.Contains("jobs.run", perms);
        Assert.Contains("market.write", perms);
        Assert.Contains("users.read", perms);
        Assert.Contains("users.manage", perms);
        Assert.Contains("support.read", perms);
        Assert.Contains("support.manage", perms);
        Assert.Contains("content.write", perms);
        Assert.Contains("audit.read", perms);
        Assert.Contains("system.manage", perms);
    }

    [Theory]
    [InlineData("MarketOps", "jobs.run", "users.manage")]
    [InlineData("SupportCRM", "support.manage", "jobs.run")]
    [InlineData("ContentEditor", "content.write", "market.write")]
    [InlineData("Analyst", "audit.read", "system.manage")]
    public void Each_role_grants_expected_scope_only(string role, string expected, string forbidden)
    {
        var perms = AdminPermissions.Resolve([role]);
        Assert.Equal(role, AdminPermissions.PrimaryRole([role]));
        Assert.Contains(expected, perms);
        Assert.DoesNotContain(forbidden, perms);
    }
}
