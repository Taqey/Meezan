using Meezan.Application.Features.Dashboard.Common.Dtos;
using Meezan.Application.Features.Watchlist.Queries.GetAlerts;
using Meezan.Application.Features.Watchlist.Queries.GetFavourites;

namespace Meezan.Application.Common.Interfaces.ReadServices;

/// <summary>Favourites and alerts.</summary>
public interface IWatchReadService
{
    Task<IReadOnlyList<FavouriteDto>> GetFavouritesAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AlertDto>> GetAlertsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Alerts whose condition holds now.</summary>
    Task<IReadOnlyList<NoticeDto>> GetActiveAlertsAsync(string userId, CancellationToken cancellationToken = default);
}
