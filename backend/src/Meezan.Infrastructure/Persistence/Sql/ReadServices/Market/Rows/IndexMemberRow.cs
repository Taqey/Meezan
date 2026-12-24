namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;

internal sealed class IndexMemberRow
{
    public int StockId { get; init; }
    public string Code { get; init; } = string.Empty;
}
