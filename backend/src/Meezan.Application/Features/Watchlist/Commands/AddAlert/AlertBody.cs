using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Watchlist.Commands.AddAlert;

public sealed record AlertBody(FavouriteKind Kind, string Code, AlertRule Rule, decimal? Threshold = null);
