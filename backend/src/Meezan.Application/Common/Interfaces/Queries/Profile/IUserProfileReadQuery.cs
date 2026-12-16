namespace Meezan.Application.Common.Interfaces.Queries.Profile;

public sealed record UserProfileDto(
    bool HasProfile,
    string ProfileJson,
    string FavoritesJson,
    string CompletedLessonsJson,
    DateTime? UpdatedAtUtc);

public sealed record UserHoldingDto(
    int Id,
    string UserId,
    string Bucket,
    string AssetName,
    decimal CurrentValueEgp,
    string? Notes,
    DateTime UpdatedAtUtc);

public interface IUserProfileReadQuery
{
    Task<UserProfileDto> GetProfileAsync(string userId, CancellationToken ct = default);
    Task<IReadOnlyList<UserHoldingDto>> GetHoldingsAsync(string userId, CancellationToken ct = default);
}
