namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class InstalmentRow
{
    public long CommitmentId { get; init; }
    public DateOnly PaidOn { get; init; }
    public decimal Amount { get; init; }
    public decimal ReservedBefore { get; init; }
}
