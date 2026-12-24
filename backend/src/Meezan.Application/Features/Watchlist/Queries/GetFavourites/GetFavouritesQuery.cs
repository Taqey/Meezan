using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Watchlist.Queries.GetFavourites;

public sealed record GetFavouritesQuery : IRequest<ApiResponse<IReadOnlyList<FavouriteDto>>>;
