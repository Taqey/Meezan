namespace Meezan.Migrate.Old;

public sealed record OldProfile(string UserId, string ProfileJson, string FavoritesJson, string CompletedLessonsJson, DateTime UpdatedAtUtc);
