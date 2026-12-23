namespace Meezan.Infrastructure.ReadServicesV1.Market.Rows;

internal sealed class IndexMemberRow
{
    public int StockId { get; init; }
    public string Code { get; init; } = string.Empty;
}
