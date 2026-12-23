using Meezan.Application.V1.Contracts.Account;
using Meezan.Domain.App;

namespace Meezan.Infrastructure.ReadServicesV1.Watch;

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
