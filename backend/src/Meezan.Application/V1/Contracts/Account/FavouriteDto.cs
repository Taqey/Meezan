namespace Meezan.Application.V1.Contracts.Account;

public sealed record FavouriteDto(
    FavouriteKind Kind,
    string Code,
    string Name,
    string? Logo = null,
    decimal? Price = null,
    decimal? ChangePct = null);
