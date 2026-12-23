using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Infrastructure.ReadServicesV1.Watch;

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
