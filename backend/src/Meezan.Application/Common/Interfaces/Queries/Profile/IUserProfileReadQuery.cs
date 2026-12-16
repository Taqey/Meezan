namespace Meezan.Application.Common.Interfaces.Queries.Profile;

public interface IUserProfileReadQuery
{
    Task<UserProfileDto> GetProfileAsync(string userId, CancellationToken ct = default);
    Task<IReadOnlyList<UserHoldingDto>> GetHoldingsAsync(string userId, CancellationToken ct = default);
}
