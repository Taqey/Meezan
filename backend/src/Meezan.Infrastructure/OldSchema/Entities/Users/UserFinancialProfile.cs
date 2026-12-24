using Meezan.Infrastructure.OldSchema.Primitives;

namespace Meezan.Infrastructure.OldSchema.Entities.Users;

public class UserFinancialProfile : AggregateRoot<int>
{
    public string UserId { get; set; } = string.Empty;
    public string ProfileJson { get; set; } = "{}";
    public string FavoritesJson { get; set; } = "[]";
    public string CompletedLessonsJson { get; set; } = "[]";
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public void UpdateSections(string? profileJson, string? favoritesJson, string? completedLessonsJson)
    {
        if (profileJson != null) ProfileJson = profileJson;
        if (favoritesJson != null) FavoritesJson = favoritesJson;
        if (completedLessonsJson != null) CompletedLessonsJson = completedLessonsJson;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
