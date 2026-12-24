using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Application.Features.Watchlist.Queries.GetFavourites;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Watch;

internal sealed class FavouriteRow
{
    public FavouriteKind Kind { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Logo { get; init; }
    public decimal? Price { get; init; }
    public decimal? ChangePct { get; init; }

    public FavouriteDto ToDto() => new(Kind, Code, Name, Logo, Price, ChangePct);
}
