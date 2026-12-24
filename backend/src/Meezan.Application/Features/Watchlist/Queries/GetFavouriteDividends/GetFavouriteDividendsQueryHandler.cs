using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Watchlist.Common.Dtos;

namespace Meezan.Application.Features.Watchlist.Queries.GetFavouriteDividends;

public sealed class GetFavouriteDividendsQueryHandler(IWatchReadService watch, IStockEventReadService events, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetFavouriteDividendsQuery, ApiResponse<IReadOnlyList<FavouriteDividendDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<FavouriteDividendDto>>> Handle(GetFavouriteDividendsQuery request, CancellationToken cancellationToken)
    {
        var names = (await watch.GetFavouritesAsync(currentUser.RequiredId(), cancellationToken)).Where(x => x.Kind == FavouriteKind.Stock).ToDictionary(x => x.Code, x => x.Name);
        var coming = await events.GetUpcomingAsync(names.Keys, time.CairoToday(), cancellationToken);
        return ApiResponse<IReadOnlyList<FavouriteDividendDto>>.Success([.. coming.Select(x => new FavouriteDividendDto(x.Ticker, names[x.Ticker], x.Day, x.Amount, x.FirstSeenOn, x.PaidOn))], Messages.Done);
    }
}
