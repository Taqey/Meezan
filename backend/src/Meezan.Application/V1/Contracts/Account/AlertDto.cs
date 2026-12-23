using Meezan.Domain.App;

namespace Meezan.Application.V1.Contracts.Account;

public sealed record AlertDto(
    long Id,
    FavouriteKind Kind,
    string Code,
    string Name,
    AlertRule Rule,
    bool IsOn,
    decimal? Threshold = null);
