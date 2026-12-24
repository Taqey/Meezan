using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Watchlist.Queries.GetFavourites;

public sealed class GetFavouritesQueryHandler(IWatchReadService watch, ICurrentUser currentUser) : IRequestHandler<GetFavouritesQuery, ApiResponse<IReadOnlyList<FavouriteDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<FavouriteDto>>> Handle(GetFavouritesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<FavouriteDto>>.Success(await watch.GetFavouritesAsync(currentUser.RequiredId(), cancellationToken), Messages.Done);
}
