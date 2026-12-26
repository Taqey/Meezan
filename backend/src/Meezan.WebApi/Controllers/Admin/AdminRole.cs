namespace Meezan.WebApi.Controllers.Admin;

public static class AdminRole
{
    public const string Name = "Admin";
    public const string SuperAdmin = "SuperAdmin";
    public const string MarketOps = "MarketOps";
    public const string SupportCrm = "SupportCRM";
    public const string ContentEditor = "ContentEditor";
    public const string Analyst = "Analyst";

    public const string Any = $"{Name},{SuperAdmin},{MarketOps},{SupportCrm},{ContentEditor},{Analyst}";
    public const string SuperAdminOnly = $"{Name},{SuperAdmin}";
    public const string MarketRead = $"{Name},{SuperAdmin},{MarketOps},{Analyst}";
    public const string MarketWrite = $"{Name},{SuperAdmin},{MarketOps}";
    public const string UsersRead = $"{Name},{SuperAdmin},{SupportCrm},{Analyst}";
    public const string UsersManage = $"{Name},{SuperAdmin},{SupportCrm}";
    public const string SupportRead = $"{Name},{SuperAdmin},{SupportCrm},{Analyst}";
    public const string SupportManage = $"{Name},{SuperAdmin},{SupportCrm}";
}
