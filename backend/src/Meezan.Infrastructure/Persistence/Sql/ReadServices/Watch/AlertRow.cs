using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Application.Features.Watchlist.Queries.GetAlerts;
using Meezan.Domain.Enums.Users;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Watch;

internal sealed class AlertRow
{
    public long Id { get; init; }
    public FavouriteKind Kind { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public AlertRule Rule { get; init; }
    public decimal? Threshold { get; init; }
    public bool IsOn { get; init; }
    public decimal? Price { get; init; }

    public AlertDto ToDto() => new(Id, Kind, Code, Name, Rule, IsOn, Threshold);
}
