namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;

internal sealed class SectorRow
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
}
