using Meezan.Application.Features.Watchlist.Common.Dtos;

namespace Meezan.Application.Features.Watchlist.Queries.GetFavourites;

public sealed record FavouriteDto(
    FavouriteKind Kind,
    string Code,
    string Name,
    string? Logo = null,
    decimal? Price = null,
    decimal? ChangePct = null);
