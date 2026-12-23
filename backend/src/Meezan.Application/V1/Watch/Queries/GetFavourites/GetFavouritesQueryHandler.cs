using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Watch.ReadServices;

namespace Meezan.Application.V1.Watch.Queries.GetFavourites;

public sealed class GetFavouritesQueryHandler(IWatchReadService watch, ICurrentUser currentUser) : IRequestHandler<GetFavouritesQuery, ApiResponse<IReadOnlyList<FavouriteDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<FavouriteDto>>> Handle(GetFavouritesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<FavouriteDto>>.Success(await watch.GetFavouritesAsync(currentUser.RequiredId(), cancellationToken), Messages.Done);
}
