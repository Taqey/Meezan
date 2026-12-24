namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin;

/// <summary>For LIKE ... ESCAPE '\': what the user typed is text, never a wildcard.</summary>
internal static class LikePattern
{
    public static string? Contains(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : $"%{text.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[")}%";
}
