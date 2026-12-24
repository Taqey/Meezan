using Meezan.Domain.Enums.Money;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class InstalmentRow
{
    public long CommitmentId { get; init; }
    public CommitmentPaymentKind Kind { get; init; }
    public DateOnly PaidOn { get; init; }
    public DateOnly DueOn { get; init; }
    public decimal Amount { get; init; }
    public decimal ReservedBefore { get; init; }
}
