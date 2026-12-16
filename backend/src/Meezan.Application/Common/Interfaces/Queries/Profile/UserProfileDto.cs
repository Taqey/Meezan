namespace Meezan.Application.Common.Interfaces.Queries.Profile;

public sealed record UserProfileDto(
    bool HasProfile,
    string ProfileJson,
    string FavoritesJson,
    string CompletedLessonsJson,
    DateTime? UpdatedAtUtc);
