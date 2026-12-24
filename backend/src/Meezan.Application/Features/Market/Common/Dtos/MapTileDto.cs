namespace Meezan.Application.Features.Market.Common.Dtos;

/// <summary>Tiles of a map: size is market value, or the number of stocks for indices.</summary>
public sealed record MapTileDto(
    string Key,
    string Name,
    decimal Size,
    decimal? ChangePct = null);
