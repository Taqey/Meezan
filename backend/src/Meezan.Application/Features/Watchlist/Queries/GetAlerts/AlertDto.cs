using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Watchlist.Queries.GetAlerts;

public sealed record AlertDto(
    long Id,
    FavouriteKind Kind,
    string Code,
    string Name,
    AlertRule Rule,
    bool IsOn,
    decimal? Threshold = null);
