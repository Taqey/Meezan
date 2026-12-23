using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Watch.ReadServices;

/// <summary>Favourites and alerts.</summary>
public interface IWatchReadService
{
    Task<IReadOnlyList<FavouriteDto>> GetFavouritesAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AlertDto>> GetAlertsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Alerts whose condition holds now.</summary>
    Task<IReadOnlyList<NoticeDto>> GetActiveAlertsAsync(string userId, CancellationToken cancellationToken = default);
}
