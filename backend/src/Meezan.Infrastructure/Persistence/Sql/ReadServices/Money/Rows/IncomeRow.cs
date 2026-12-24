using Meezan.Domain.Enums.Money;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class IncomeRow
{
    public IncomeKind Kind { get; init; }
    public decimal? UsualAmount { get; init; }
    public int? FromDay { get; init; }
    public int? ToDay { get; init; }
}
