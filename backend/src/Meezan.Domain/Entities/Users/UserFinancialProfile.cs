namespace Meezan.Domain.Entities;

public class UserFinancialProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string ProfileJson { get; set; } = "{}";
    public string FavoritesJson { get; set; } = "[]";
    public string CompletedLessonsJson { get; set; } = "[]";
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
