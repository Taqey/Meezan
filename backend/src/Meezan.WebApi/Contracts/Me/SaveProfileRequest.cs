namespace Meezan.WebApi.Contracts.Me;

public sealed record SaveProfileRequest(string? ProfileJson, string? FavoritesJson, string? CompletedLessonsJson);
