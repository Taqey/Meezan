namespace Meezan.Infrastructure.ReadServicesV1.Money.Rows;

internal sealed class DayTotalRow
{
    public DateOnly SpentOn { get; init; }
    public decimal Total { get; init; }
}
