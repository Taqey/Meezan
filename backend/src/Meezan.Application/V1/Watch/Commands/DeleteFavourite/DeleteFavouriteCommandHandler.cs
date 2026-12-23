using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Watch.Helpers;

namespace Meezan.Application.V1.Watch.Commands.DeleteFavourite;

public sealed class DeleteFavouriteCommandHandler(IUnitOfWork work, ICurrentUser currentUser) : IRequestHandler<DeleteFavouriteCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteFavouriteCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        if (await WatchedItems.FindAsync(work, request.Kind, request.Code, cancellationToken) is not { } id) return ApiResponse.NotFound(Messages.NotFound);

        var favourite = request.Kind == FavouriteKind.Stock ? await work.Favourites.GetStockAsync(userId, id, cancellationToken) : await work.Favourites.GetFundAsync(userId, id, cancellationToken);
        if (favourite is null) return ApiResponse.Success(Messages.Deleted);

        work.Favourites.Remove(favourite);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Deleted);
    }
}
