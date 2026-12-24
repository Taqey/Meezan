using Meezan.Application.Features.Watchlist.Common.Dtos;

namespace Meezan.Application.Features.Watchlist.Commands.AddFavourite;

public sealed record WatchBody(FavouriteKind Kind, string Code);
