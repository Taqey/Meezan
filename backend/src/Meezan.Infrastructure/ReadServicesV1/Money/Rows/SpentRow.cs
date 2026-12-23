namespace Meezan.Infrastructure.ReadServicesV1.Money.Rows;

internal sealed class SpentRow
{
    public DateOnly SpentOn { get; init; }
    public decimal Essentials { get; init; }
    public decimal Extras { get; init; }
}
