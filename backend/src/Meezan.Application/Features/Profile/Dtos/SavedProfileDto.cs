namespace Meezan.Application.Features.Profile.Dtos;

public sealed record SavedProfileDto(
    bool HasProfile,
    string ProfileJson,
    string FavoritesJson,
    string CompletedLessonsJson,
    DateTime UpdatedAtUtc);
