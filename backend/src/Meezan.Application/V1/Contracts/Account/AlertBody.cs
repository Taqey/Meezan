using Meezan.Domain.App;

namespace Meezan.Application.V1.Contracts.Account;

public sealed record AlertBody(FavouriteKind Kind, string Code, AlertRule Rule, decimal? Threshold = null);
