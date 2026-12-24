namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class DayTotalRow
{
    public DateOnly SpentOn { get; init; }
    public decimal Total { get; init; }
}
