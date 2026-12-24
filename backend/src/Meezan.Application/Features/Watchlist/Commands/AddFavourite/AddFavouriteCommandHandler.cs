using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Application.Features.Watchlist.Common.Helpers;
using Meezan.Domain.Entities.Users;

namespace Meezan.Application.Features.Watchlist.Commands.AddFavourite;

public sealed class AddFavouriteCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddFavouriteCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(AddFavouriteCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, now) = (request.Body, currentUser.RequiredId(), time.UtcNow());
        if (await WatchedItems.FindAsync(work, body.Kind, body.Code, cancellationToken) is not { } id) return ApiResponse.NotFound(Messages.NotFound);

        var isStock = body.Kind == FavouriteKind.Stock;
        var existing = isStock ? await work.Favourites.GetStockAsync(userId, id, cancellationToken) : await work.Favourites.GetFundAsync(userId, id, cancellationToken);
        if (existing is not null) return ApiResponse.Success(Messages.Saved);

        work.Favourites.Add(isStock ? Favourite.OfStock(userId, id, now) : Favourite.OfFund(userId, id, now));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
