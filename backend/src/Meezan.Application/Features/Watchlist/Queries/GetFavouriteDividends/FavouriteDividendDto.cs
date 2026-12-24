namespace Meezan.Application.Features.Watchlist.Queries.GetFavouriteDividends;

/// <summary>A coming dividend of a saved stock. The app decides when to tell.</summary>
/// <param name="ExDay">The first day the share trades without this cash.</param>
public sealed record FavouriteDividendDto(string Code, string Name, DateOnly ExDay, decimal Amount, DateOnly FirstSeenOn, DateOnly? PaidOn = null);
