namespace Meezan.Infrastructure.Persistence.Dapper.Queries;

internal sealed class ProfileRow
{
    public string ProfileJson { get; set; } = "{}";
    public string FavoritesJson { get; set; } = "[]";
    public string CompletedLessonsJson { get; set; } = "[]";
    public DateTime? UpdatedAtUtc { get; set; }
}
