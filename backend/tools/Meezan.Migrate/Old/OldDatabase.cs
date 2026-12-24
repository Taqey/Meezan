using Dapper;
using Microsoft.Data.SqlClient;

namespace Meezan.Migrate.Old;

/// <summary>Everything worth moving, read once with named columns. Nothing here can write.</summary>
public sealed record OldDatabase(
    IReadOnlyList<OldUser> Users, IReadOnlyList<OldUserRole> Roles, IReadOnlyList<OldLogin> Logins, IReadOnlyList<OldToken> Tokens, IReadOnlyList<OldProfile> Profiles, IReadOnlyList<OldHolding> Holdings,
    IReadOnlyList<OldFund> Funds, IReadOnlyList<OldFundClass> FundClasses, IReadOnlyList<OldShariahOverride> ShariahOverrides, IReadOnlyList<OldSetting> Settings, IReadOnlyList<OldJob> Jobs, IReadOnlyList<OldLesson> Lessons)
{
    private const string UsersSql = """
        SELECT u.Id, u.UserName, u.NormalizedUserName, u.Email, u.NormalizedEmail, u.EmailConfirmed, u.PasswordHash, u.SecurityStamp, u.ConcurrencyStamp,
               u.PhoneNumber, u.PhoneNumberConfirmed, u.TwoFactorEnabled, u.LockoutEnd, u.LockoutEnabled, u.AccessFailedCount, u.CreatedAtUtc
        FROM dbo.AspNetUsers u ORDER BY u.CreatedAtUtc, u.Id;
        """;

    private const string RolesSql = "SELECT x.UserId, r.Name AS Role FROM dbo.AspNetUserRoles x JOIN dbo.AspNetRoles r ON r.Id = x.RoleId WHERE r.Name IS NOT NULL;";
    private const string LoginsSql = "SELECT l.UserId, l.LoginProvider, l.ProviderKey, l.ProviderDisplayName FROM dbo.AspNetUserLogins l;";
    private const string TokensSql = "SELECT t.UserId, t.LoginProvider, t.Name, t.Value FROM dbo.AspNetUserTokens t;";
    private const string ProfilesSql = "SELECT p.UserId, p.ProfileJson, p.FavoritesJson, p.CompletedLessonsJson, p.UpdatedAtUtc FROM dbo.UserFinancialProfiles p;";
    private const string HoldingsSql = "SELECT h.UserId, h.Bucket, h.CurrentValueEgp, h.UpdatedAtUtc FROM dbo.UserPortfolioHoldings h ORDER BY h.Id;";
    private const string FundsSql = "SELECT f.Id, f.Code, f.Slug, f.DisplayName, f.IsNameManuallyEdited FROM dbo.Funds f;";

    private const string FundClassesSql = """
        SELECT o.Id, f.Code, n.Slug, CAST(o.Action AS int) AS Action, o.CreatedBy
        FROM dbo.FundClassificationOverrides o JOIN dbo.Funds f ON f.Id = o.FundId JOIN dbo.FundClassificationNodes n ON n.Id = o.NodeId ORDER BY o.Id;
        """;

    private const string ShariahSql = """
        SELECT s.Ticker, COALESCE(m.CoreActivityCompliantOverride, m.CoreActivityCompliant) AS ActivityOk, COALESCE(m.CategoryArOverride, m.CategoryAr) AS ActivityAr, COALESCE(m.CategoryEnOverride, m.CategoryEn) AS ActivityEn,
               COALESCE(m.HaramRevenuePercentageOverride, m.SpHaramEarningPercentage) AS ProhibitedIncomePct, COALESCE(m.LoansPercentageOverride, m.LoansPercentage) AS InterestDebtPct,
               COALESCE(m.HaramRevenuePercentageOverride, m.HaramEarningsPercentage) AS MusaffaRatePct, COALESCE(m.HaramRevenuePercentageOverride, m.SpHaramEarningPercentage) AS SpRatePct, m.AaoifiHaramEarningPerShare AS AaoifiIncomePerShare
        FROM dbo.StockShariahMetrics m JOIN dbo.Stocks s ON s.Id = m.StockId
        WHERE m.CoreActivityCompliantOverride IS NOT NULL OR m.CategoryArOverride IS NOT NULL OR m.CategoryEnOverride IS NOT NULL OR m.HaramRevenuePercentageOverride IS NOT NULL OR m.LoansPercentageOverride IS NOT NULL;
        """;

    private const string SettingsSql = "SELECT s.[Key], s.Value FROM dbo.SystemSettings s;";
    private const string JobsSql = "SELECT j.JobKey, j.Enabled FROM dbo.JobSettings j;";

    private const string LessonsSql = """
        SELECT l.Slug, l.TrackKey, l.TrackTitleAr, l.TrackOrder, l.LessonOrder, l.TitleAr, l.SummaryAr, l.ContentMarkdown, l.VisualKey, l.QuizJson, l.ActionRoute, l.ActionLabelAr, l.IsPublished, l.UpdatedAtUtc
        FROM dbo.LearningLessons l;
        """;

    public static async Task<OldDatabase> ReadAsync(string connectionString, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        return new(
            await Read<OldUser>(UsersSql), await Read<OldUserRole>(RolesSql), await Read<OldLogin>(LoginsSql), await Read<OldToken>(TokensSql), await Read<OldProfile>(ProfilesSql), await Read<OldHolding>(HoldingsSql),
            await Read<OldFund>(FundsSql), await Read<OldFundClass>(FundClassesSql), await Read<OldShariahOverride>(ShariahSql), await Read<OldSetting>(SettingsSql), await Read<OldJob>(JobsSql), await Read<OldLesson>(LessonsSql));

        async Task<IReadOnlyList<T>> Read<T>(string sql) => (await connection.QueryAsync<T>(new CommandDefinition(sql, cancellationToken: cancellationToken))).AsList();
    }
}
